using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Helpers;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Documents.Enums;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Z.EntityFramework.Plus;
using EM.Utilities;
using System.Web.UI.WebControls;

namespace EM.Entities.Repositories
{
    public class EquityHolderRepository : SessionInfoRepository, IEquityHolderRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<EquityHolderRepository>();
        private readonly IBrokerRepository _brokerRepository;
        private readonly IFeatureRepository _featureRepo;
        private readonly IUserManagementRepository _userManagementRepository;
        private readonly ILongSharesQueryFactory _longSharesQuery;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private readonly IEquityHolderAttributeMappingRepository _paMappingRepo;

        public EquityHolderRepository(IOracleContext databaseContext,
            IBrokerRepository brokerRepository,
            IFeatureRepository featureRepo,
            IUserManagementRepository userManagementRepository,
            ILongSharesQueryFactory longSharesQuery,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null,
            IEquityHolderAttributeMappingRepository paMappingRepo = null)
            : base(databaseContext)
        {
            _brokerRepository = brokerRepository;
            _featureRepo = featureRepo;
            _userManagementRepository = userManagementRepository;
            _longSharesQuery = longSharesQuery;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
            _paMappingRepo = paMappingRepo;
        }


        /// <summary>
        /// Equityholder counts with entity framework
        /// </summary>
        /// <param name="companyID"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <returns></returns>
        [Trace]
        public int CountEquityholders(int companyID, DateTime asOfDate, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyID);

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters, asOfDate, companyID);
                predicate = predicate.And(filterPredicate);
            }

            var baseEntities = context.EMS_EQUITYHOLDERS.AsExpandable().Where(predicate);

            var count = (from e in baseEntities
                         from d in e.EMS_EQUITYHOLDER_DATA
                         where e.EQUITYHOLDERID == d.EQUITYHOLDERID
                               && d.ASOFDATE == e.EMS_EQUITYHOLDER_DATA.Where(x => x.ASOFDATE <= asOfDate && x.EQUITYHOLDERID == e.EQUITYHOLDERID).Max(x => x.ASOFDATE)
                         select e.EQUITYHOLDERID).Count();

            return count;
        }

        /// <summary>
        /// Returns list of equity holders. Tax IDs are not included.
        /// </summary>
        /// <param name="companyID">Which company to pull equityholders from</param>
        /// <param name="pageSize">Items per page</param>
        /// <param name="page">Page number</param>
        /// <param name="asOfDate">AsOfDate</param>
        /// <param name="filters"></param>
        /// <returns></returns>
        [Trace]
        public ICollection<EquityHolder> GetEquityholders(int companyID, int pageSize, int page, DateTime asOfDate, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyID);

            var sort = ParseEqhSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters, asOfDate, companyID);
                predicate = predicate.And(filterPredicate);
            }
            // ef
            var equityholders = QueryEquityHolders(asOfDate, pageSize, page, predicate, null, null, sort, sortDescending);
            return equityholders;
        }


        /// <summary>
        /// Returns list of equity holders to popuate the participant search field when creating new disposition.
        /// </summary>
        /// <param name="companyID">Which company to pull equityholders from</param>
        /// <param name="asOfDate">AsOfDate</param>
        /// <param name="filters"></param>
        /// <returns></returns>
        [Trace]
        public List<EquityHolder> GetEsppParticipantsForDisposition(int companyID, DateTime asOfDate, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyID);

            var sort = ParseEqhSortColumn(sortColumn);

            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters, asOfDate, companyID);
                predicate = predicate.And(filterPredicate);
            }
            // ef
            var equityholders = QueryEsppParticipantsForDisposition(predicate, sort, sortDescending);
            return equityholders;
        }

        [Trace]
        private List<EquityHolder> QueryEsppParticipantsForDisposition(Expression<Func<EMS_EQUITYHOLDER, bool>> predicate, string sortColumn = "Id", bool sortDescending = false)
        {
            var baseEntities = context.EMS_EQUITYHOLDERS.AsExpandable().Where(predicate);
            var entities = (from e in baseEntities
                            from tr in context.ESPP_EMPLOYEE_TRANSACTIONS
                            where tr.TRANSACTIONTYPECODE == "PURCHASE"
                            && e.EQUITYHOLDERID == tr.EQUITYHOLDERID
                            select new
                            {
                                Id = e.EQUITYHOLDERID,
                                CompanyId = e.COMPANYID,
                                Firstname = e.FIRSTNAME,
                                MiddleName = e.MIDDLENAME,
                                Lastname = e.LASTNAME,
                                EquityHolderCode = e.EQUITYHOLDERCODE,
                                OwnerName = e.OWNERNAME,
                                NickName = e.NICKNAME,
                                Email = e.EMAILADDRESS,
                                RefField = e.REFERENCEFIELD,
                                DateOfBirth = e.DATEOFBIRTH
                            });

            var distincts = entities.Distinct(x => x.Id);
            var translator = new EquityHolderEnumTranslator();

            var equityHolders = new List<EquityHolder>();

            foreach (var entity in distincts)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.Id.ToInt();
                eqh.CompanyId = entity.CompanyId.ToInt();
                eqh.FirstName = entity.Firstname ?? "";
                eqh.MiddleName = entity.MiddleName ?? "";
                eqh.LastName = entity.Lastname ?? "";
                eqh.EquityHolderCode = entity.EquityHolderCode ?? "";
                eqh.OwnerName = entity.OwnerName ?? "";
                eqh.NickName = entity.NickName ?? "";
                eqh.EmailAddress = entity.Email ?? "";
                eqh.ReferenceField = entity.RefField ?? "";
                eqh.DateOfBirth = entity.DateOfBirth?.Date;
                eqh.CompanyId = entity.CompanyId.ToInt();
                equityHolders.Add(eqh);
            }

            return equityHolders;
        }

        /// <summary>
        /// Returns a list of equity holders for purchase.
        /// </summary>
        /// <param name="companyId">Which company to pull equityholders from</param>
        /// <param name="purchasePeriodId">AsOfDate</param>
        /// <returns></returns>
        [Trace]
        public List<EquityHolder> GetEsppParticipantsForPurchases(int companyId, int purchasePeriodId)
        {

            var entities = (from en in context.ESPP_EMPLOYEE_ENROLLMENTS
                            from eqh in context.EMS_EQUITYHOLDERS
                            from pp in context.ESPP_PURCHASE_PERIODS
                            where
                                en.EQUITYHOLDERID == eqh.EQUITYHOLDERID && pp.OFFERINGPERIODID == en.OFFERINGPERIODID &&
                                en.ENROLLMENTSTATUS == "Y" && pp.PURCHASEPERIODID == purchasePeriodId && eqh.COMPANYID == companyId
                            select new
                            {
                                Id = eqh.EQUITYHOLDERID,
                                CompanyId = eqh.COMPANYID,
                                FirstName = eqh.FIRSTNAME,
                                MiddleName = eqh.MIDDLENAME,
                                LastName = eqh.LASTNAME,
                                EquityHolderCode = eqh.EQUITYHOLDERCODE,
                                OwnerName = eqh.OWNERNAME,
                                NickName = eqh.NICKNAME,
                            });

            var equityHolders = new List<EquityHolder>();

            foreach (var entity in entities)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.Id.ToInt();
                eqh.FirstName = entity.FirstName ?? "";
                eqh.MiddleName = entity.MiddleName ?? "";
                eqh.LastName = entity.LastName ?? "";
                eqh.EquityHolderCode = entity.EquityHolderCode ?? "";
                eqh.OwnerName = entity.OwnerName ?? "";
                eqh.CompanyId = entity.CompanyId.ToInt();
                equityHolders.Add(eqh);
            }

            return equityHolders;
        }

        [Trace]
        public async Task<bool> ValidateFilter(int id, int userId, int companyId, EquityHolderFilterLevel level)
        {
            var filterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            var equityHolderPredicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            equityHolderPredicate = equityHolderPredicate.And(x => x.EQUITYHOLDERID == id && x.COMPANYID == companyId);
            equityHolderPredicate = equityHolderPredicate.And(filterPredicate);
            var equityHolderExists = context.EMS_EQUITYHOLDERS.AsExpandable().AnyAsync(equityHolderPredicate);

            await Task.WhenAll(equityHolderExists);

            return equityHolderExists.Result;
        }

        /// <summary>
        /// Get Equityholders with procedure
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="page"></param>
        /// <param name="asOfDate"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public Tuple<int, List<EquityHolder>> GetEquityholdersWithSprocNew(int userId, int companyId, int pageSize, int page, DateTime asOfDate, Dictionary<string, List<string>> filters = null, string sortColumn = "Id", bool sortDescending = false)
        {
            var count = 0;
            var equityholders = new List<EquityHolder>();
            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                BuildFilterPredicateForProc(filters, asOfDate, companyId, userId);
                count = GetEquityholderCountUsingProc(companyId, asOfDate);
                var sort = ParseEqhSortColumn(sortColumn);
                equityholders = QueryEquityHoldersWithSproc(asOfDate, pageSize, page, companyId, sort, sortDescending);
            }
            var tuple = Tuple.Create(count, equityholders);
            return tuple;
        }

        /// <summary>
        /// Determines if the equity holder ID exists and is associated with the company ID
        /// </summary>
        /// <param name="equityHolderID">EQUITYHOLDERID</param>
        /// <param name="companyId">Safety check</param>
        /// <returns></returns>
        [Trace]
        public bool Exists(int equityHolderID, int companyId)
        {
            return context.EMS_EQUITYHOLDERS.Any(x => x.EQUITYHOLDERID == equityHolderID && x.COMPANYID.HasValue && x.COMPANYID == companyId);
        }

        /// <summary>
        /// Retrieves all equityholder details to include tax ID
        /// </summary>
        /// <param name="equityHolderID">EQUITYHOLDERID</param>
        /// <param name="companyId">Safety check</param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        [Trace]
        public EquityHolder FindById(int equityHolderID, int companyId, DateTime asOfDate)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderID);

            var equityholder = QueryEquityHolders(asOfDate, 1, 1, predicate, equityHolderID).FirstOrDefault();
            if (equityholder == null)
                return null;

            string taxid = context.Database.SqlQuery<string>("SELECT DECRYPT(TAXID) FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :EQUITYHOLDERID", equityHolderID).FirstOrDefault();
            equityholder.TaxID = taxid;

            equityholder.ResidentialAddress = GetAddress(equityHolderID, companyId, asOfDate, AddressType.Residential);
            equityholder.BusinessAddress = GetAddress(equityHolderID, companyId, asOfDate, AddressType.Work);

            return equityholder;

        }

        [Trace]
        public EquityHolder FindByUserId(int userId, int companyId, DateTime asOfDate)
        {
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.USERID == userId);

            var equityholder = QueryEquityHolders(asOfDate, 1, 1, predicate, null, userId).FirstOrDefault() ?? new EquityHolder();
            string taxid = context.Database.SqlQuery<string>("SELECT DECRYPT(TAXID) FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :EQUITYHOLDERID", equityholder.Id).FirstOrDefault();
            equityholder.TaxID = taxid;
            equityholder.ResidentialAddress = GetAddress(equityholder.Id, companyId, asOfDate, AddressType.Residential);
            equityholder.BusinessAddress = GetAddress(equityholder.Id, companyId, asOfDate, AddressType.Work);

            return equityholder;
        }

        /// <summary>
        /// Used for proxy equityholder selection. Returns a small subset of equityholder info for a given range of equityholder IDs.
        /// </summary>
        /// <param name="equityHolderIds"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ICollection<EquityHolder> FindByIds(ICollection<int> equityHolderIds, int companyId)
        {
            var matchedEntities =
                context.EMS_EQUITYHOLDERS.Where(
                    x =>
                        equityHolderIds.Contains(x.EQUITYHOLDERID.ToInt())).ToList();
            var mappedEntities = new List<EquityHolder>();
            foreach (var entity in matchedEntities)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.EQUITYHOLDERID.ToInt();
                eqh.FirstName = entity.FIRSTNAME;
                eqh.LastName = entity.LASTNAME;
                eqh.EquityHolderCode = entity.EQUITYHOLDERCODE;
                eqh.UserId = (entity.USERID ?? 0).ToInt();
                eqh.ReferenceField = entity.REFERENCEFIELD;
                eqh.EmailAddress = entity.EMAILADDRESS;
                eqh.CompanyId = (entity.COMPANYID ?? 0).ToInt();
                eqh.NickName = entity.NICKNAME;
                eqh.DateOfBirth = entity.DATEOFBIRTH ?? new DateTime();
                eqh.OwnerName = entity.OWNERNAME;
                eqh.RetirementEligibilityDate = entity.RETELIGIBILITYDATE ?? new DateTime();
                eqh.Comments = entity.PARTICIPANTCOMMENT;
                mappedEntities.Add(eqh);
            }
            return mappedEntities;
        }

        [Trace]
        public EquityHolder FindByEquityholderCode(int companyId, string equityholderCode, bool caseInsensitive = false)
        {
            EMS_EQUITYHOLDER entity;
            if (string.IsNullOrWhiteSpace(equityholderCode) || !caseInsensitive)
            {
                entity = context.EMS_EQUITYHOLDERS.Where(x => x.EQUITYHOLDERCODE == equityholderCode && x.COMPANYID == companyId).FirstOrDefault();
            }
            else
            {
                entity = context.EMS_EQUITYHOLDERS.Where(x =>
                    x.EQUITYHOLDERCODE != null &&
                    x.EQUITYHOLDERCODE.ToUpper() == equityholderCode.ToUpper() &&
                    x.COMPANYID == companyId)
                    .FirstOrDefault();
            }

            var eqh = new EquityHolder();
            if (entity == null)
            {
                return eqh;
            }
            eqh.Id = entity.EQUITYHOLDERID.ToInt();
            eqh.FirstName = entity.FIRSTNAME;
            eqh.LastName = entity.LASTNAME;
            eqh.EquityHolderCode = entity.EQUITYHOLDERCODE;
            eqh.UserId = (entity.USERID ?? 0).ToInt();
            eqh.ReferenceField = entity.REFERENCEFIELD;
            eqh.EmailAddress = entity.EMAILADDRESS;
            eqh.CompanyId = (entity.COMPANYID ?? 0).ToInt();
            eqh.NickName = entity.NICKNAME;
            eqh.DateOfBirth = entity.DATEOFBIRTH;
            eqh.OwnerName = entity.OWNERNAME;
            eqh.RetirementEligibilityDate = entity.RETELIGIBILITYDATE;
            eqh.Comments = entity.PARTICIPANTCOMMENT;
            return eqh;
        }

        [Trace]
        public int? FindIdByQualifier(int companyId, EquityHolderQualifier qualifier)
        {
            if (qualifier == null || string.IsNullOrWhiteSpace(qualifier.ResidentialPostalCodeFirstFive) || string.IsNullOrWhiteSpace(qualifier.TaxIdLastFour))
            {
                return null;
            }

            var postalCode = qualifier.CaseInsensitive ? qualifier.ResidentialPostalCodeFirstFive.ToUpper() : qualifier.ResidentialPostalCodeFirstFive;
            var taxId = qualifier.CaseInsensitive ? qualifier.TaxIdLastFour.ToUpper() : qualifier.TaxIdLastFour;
            if (postalCode.Length > 5)
            {
                postalCode = postalCode.Substring(0, 5);
            }
            if (taxId.Length > 4)
            {
                taxId = taxId.Substring(taxId.Length - 4);
            }
            // accounting for rogue time in the timestamp
            var startDate = qualifier.DateOfBirth.Date;
            var endDate = qualifier.DateOfBirth.AddDays(1).Date;

            // Raw sql is required because EF does not support table decrypt
            string taxIdFilter = qualifier.CaseInsensitive ? "UPPER(SUBSTR(DECRYPT(e.taxid), -4))" : "SUBSTR(DECRYPT(e.taxid), -4)";
            decimal[] matchingEqHolderIds = context.Database.SqlQuery<EquityHolderPostalCode>($@"
                    SELECT x.EquityHolderId, x.PostalCode
                    FROM (
                      SELECT
                        e.equityholderid,
                        l.postalcode,
                        ROW_NUMBER() OVER (PARTITION BY l.equityholderid ORDER BY l.asofdate DESC) dateRank
                      FROM ems_equityholder e
                      INNER JOIN ems_equityholder_location l ON
                          l.equityholderid = e.equityholderid
                      WHERE e.companyid = :companyId
                        AND e.dateofbirth IS NOT NULL
                        AND e.taxid IS NOT NULL
                        AND {taxIdFilter} = :taxId
                        AND e.dateofbirth >= :startdate
                        AND e.dateofbirth < :enddate
                        AND l.locationtypecode = 'R'
                        AND l.asofdate <= :asOfDate
                    ) x
                    WHERE x.dateRank = 1 AND x.postalcode IS NOT NULL", companyId, taxId, startDate, endDate, qualifier.AsOfDate)
                .ToArray()          // materialize collection of matching equity holders and their most recent res postal codes
                .Where(x => !string.IsNullOrEmpty(x.PostalCode) &&
                    (qualifier.CaseInsensitive ? x.PostalCode.ToUpper() : x.PostalCode).StartsWith(postalCode))
                .Select(x => x.EquityHolderId)
                .ToArray();

            var count = matchingEqHolderIds.Count();
            if (count == 1)
            {
                return matchingEqHolderIds.First().ToInt();
            }
            if (count > 1)
            {
                Log.Error("Equity holder qualifier collision (Colliding IDs: {CollidingIds})", string.Join(", ", matchingEqHolderIds.Select(x => x.ToString())));
            }

            return null;
        }

        [Trace]
        public List<EquityHolderDataShallow> GetEquityHolderData(int companyId, int equityHolderId)
        {
            var begin = DateTime.Now;
            if (companyId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(companyId), "Argument must be greater than zero.");
            }
            if (equityHolderId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(equityHolderId), "Argument must be greater than zero.");
            }
            var entities = context.Database.SqlQuery<EquityHolderDataRaw>(
                @"begin pkg_espp_equityholderdata.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var equityHolderData = new List<EquityHolderDataShallow>();
            EquityHolderDataShallow equityHolderDatum;
            var translator = new EquityHolderEnumTranslator();
            foreach (var entity in entities)
            {
                equityHolderDatum = new EquityHolderDataShallow();
                equityHolderDatum.AnnualSalary = entity.ANNUALSALARY;
                equityHolderDatum.AsOfDate = entity.ASOFDATE;
                equityHolderDatum.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                equityHolderDatum.Relationship = translator.TranslateEquityHolderRelationship(entity.RELATIONSHIPTOCOMPANYCODE);
                equityHolderDatum.Status = translator.TranslateEquityHolderStatus(entity.STATUSCODE);
                equityHolderData.Add(equityHolderDatum);
            }

            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {EquityHolderDataCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, equityHolderData.Count);

            return equityHolderData;
        }

        [Trace]
        public EquityHolderOptions GetEquityHolderOptions(int companyId)
        {
            var options = new EquityHolderOptions();
            options.AddressCountries = GetAddressCountries(companyId);
            options.AddressDistricts = GetAddressDistricts(companyId);
            options.AddressStates = GetAddressStates(companyId);
            options.Branches = GetBranches(companyId);
            options.Citizenship = GetCitizenship(companyId);
            options.CompensationSources = options.Citizenship;
            options.Departments = GetDepartments(companyId);
            options.ExerciseTaxTreatments = GetExerciseTaxTreatments();
            options.ExpatriateTaxStatuses = GetExpatriateTaxStatus();
            options.ExperienceGroups = GetExperienceGroups(companyId);
            options.HomeCountries = options.Citizenship;
            options.HostCountries = options.Citizenship;
            options.Relationships = GetRelationships();
            options.Sections = GetSections(companyId);
            options.SecurityHolderCategories = GetSecurityHolderCategories(companyId);
            options.Statuses = GetStatus();
            options.Subsidiaries = GetSubsidiaries(companyId);
            options.TaxEntities = GetTaxEntityCodes(companyId);
            options.TerminationTypes = GetTerminationTypes();
            options.Titles = GetTitles(companyId);
            options.AccountAssociation = GetAccountAssociationCode();
            options.AccountType = GetAccountTypeCode();
            return options;
        }

        [Trace]
        public EquityHolderOptions GetEquityHolderOptionsWithFuture(int companyId)
        {


            var futures = new
            {
                AddressCountries = RetrieveLookupAsFuture(LookupCategory.Country, companyId),
                AddressDistricts = RetrieveLookupAsFuture(LookupCategory.DistrictOrRegion, companyId),
                AddressStates = RetrieveLookupAsFuture(LookupCategory.State, companyId),
                Beneficiaries = RetrieveLookupAsFuture(LookupCategory.Beneficiary),
                Branches = RetrieveLookupAsFuture(LookupCategory.Branch, companyId),
                Citizenship = RetrieveLookupAsFuture(LookupCategory.Country, companyId),
                CompensationSource = RetrieveLookupAsFuture(LookupCategory.Country, companyId),
                Department = RetrieveLookupAsFuture(LookupCategory.Department, companyId),
                ExerciseTaxTreatments = RetrieveLookupAsFuture(LookupCategory.ExerciseTaxTreatment),
                ExpatriateTaxStatuses = RetrieveLookupAsFuture(LookupCategory.ExpatriateTaxStatus),
                ExperienceGroups = RetrieveLookupAsFuture(LookupCategory.ExperienceGroup, companyId),
                Sections = RetrieveLookupAsFuture(LookupCategory.Section, companyId),
                SecurityHolderCategories = RetrieveLookupAsFuture(LookupCategory.SecurityHolderCategory, companyId),
                Subsidiaries = RetrieveLookupAsFuture(LookupCategory.SubsidiaryCode, companyId),
                TerminationTypes = RetrieveTerminationReasonsAsFuture(companyId),
                Titles = RetrieveLookupAsFuture(LookupCategory.JobTitle, companyId),
            };

            var options = new EquityHolderOptions();
            options.AddressCountries = futures.AddressCountries.ToDictionary(x => (int)x.LOOKUPID, x => x.DESCRIPTION);
            options.AddressDistricts = futures.AddressDistricts.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.AddressStates = futures.AddressStates.ToDictionary(x => (int)x.LOOKUPID, x => x.DESCRIPTION);
            options.Beneficiaries = futures.Beneficiaries.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.Branches = futures.Branches.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.Citizenship = futures.Citizenship.ToDictionary(x => (int)x.LOOKUPID, x => x.DESCRIPTION);
            options.CompensationSources = options.Citizenship;
            options.Departments = futures.Department.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.ExerciseTaxTreatments = futures.ExerciseTaxTreatments.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.ExpatriateTaxStatuses = futures.ExpatriateTaxStatuses.ToDictionary(x => (int)x.LOOKUPID, x => x.DESCRIPTION);
            options.ExperienceGroups = futures.ExperienceGroups.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.HomeCountries = options.Citizenship;
            options.HostCountries = options.Citizenship;
            options.Sections = futures.Sections.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.SecurityHolderCategories = futures.SecurityHolderCategories.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.Subsidiaries = futures.Subsidiaries.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.TaxEntities = GetTaxEntityCodes(companyId); //use same call
            options.TerminationTypes = futures.TerminationTypes.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.Titles = futures.Titles.ToDictionary(x => (int)x.LOOKUPID, x => x.VALUE);
            options.UserCodes = GetUserCodes(companyId);
            options.Statuses = GetStatus(); //add after calls
            options.Relationships = GetRelationships();  // add after calls
            options.AccountAssociation = GetAccountAssociationCode();
            options.AccountType = GetAccountTypeCode();
            options.CountryCurrency = GetCountryCurrency(companyId);
            return options;
        }

        [Trace]
        public ISaveEquityHolderResult CreateEquityHolder(EquityHolder equityHolder, int companyId, int userId)
        {
            var result = new SaveEquityHolderResult();
            try
            {
                result = PersistEquityHolder(equityHolder, companyId, userId, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save equity holder: {EquityHolderCode}", equityHolder.EquityHolderCode);
                result.Errors.Add("Database error during save operation.");
#if DEBUG
                result.Errors.Add(ex.Message);
#endif
                throw;
            }
            return result;
        }

        [Trace]
        public ISaveEquityHolderResult UpdateEquityHolder(EquityHolder equityHolder, int companyId, int userId, bool applyRetirementDatetoAllGrants = false, bool applyTaxRetirementDatetoAllGrants = false)
        {
            var result = new SaveEquityHolderResult();

            try
            {
                result = PersistEquityHolder(equityHolder, companyId, userId, false, applyRetirementDatetoAllGrants, applyTaxRetirementDatetoAllGrants);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save equity holder: {EquityHolderCode} ({EquityHolderId})", equityHolder.EquityHolderCode, equityHolder.Id);
                result.Errors.Add("Database error during save operation.");
#if DEBUG
                result.Errors.Add(ex.Message);
#endif
                throw;
            }


            return result;
        }

        [Trace]
        public ISaveResult[] DeleteEquityHolders(int companyId, params int[] ids)
        {
            return ids.Select(id => DeleteEquityHolder(id, companyId)).ToArray();
        }

        [Trace]
        public ISaveResult DeleteEquityHolder(int id, int companyId)
        {
            var result = new SaveResult();
            var hasLots = _longSharesQuery.GetHasLsLotsQry().Any(x => x.EQUITYHOLDERID == id);
            if (hasLots)
            {
                Log.Error("Cannot delete selected equityHolder as it has active lots; EquityHolderId = {EquityHolderId}", id);
                result.Errors.Add("Cannot delete selected equityHolder as it has active lots.");
                return result;
            }

            // can't use EF due to trigger problems with this tabler
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    EquityHolder eqhContactInfo = this.FindById(id, companyId, DateTime.Now);
                    List<COMPANY_CONTACT> contacts = context.COMPANY_CONTACT.Where(cc => cc.COMPANYID == companyId && cc.EQUITYHOLDERID == id).ToList();
                    string title = eqhContactInfo.EquityHolderCompanyInfo?.Title;
                    decimal? jobLookup = string.IsNullOrEmpty(title) ? null as decimal? : context.BS__LOOKUP_VALUES
                            .Where(v => v.COMPANYID == eqhContactInfo.CompanyId &&
                                v.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle &&
                                v.VALUE == title)
                            .Select(v => v.LOOKUPID)
                            .FirstOrDefault();
                    string resCellPhone = context.EMS_EQUITYHOLDERS
                        .Where(eqh => eqh.COMPANYID == companyId && eqh.EQUITYHOLDERID == id)
                        .SelectMany(eqh => eqh.EMS_EQUITYHOLDER_LOCATION)
                        .Where(l => l.LOCATIONTYPECODE == "R")
                        .Select(l => l.CELLPHONE)
                        .FirstOrDefault();
                    foreach (COMPANY_CONTACT contact in contacts)
                    {
                        contact.ContactInfo = new Users.BS__EMS_CONTACT_INFO()
                        {
                            //ADDRESSLINE1 = eqhContactInfo.ResidentialAddress.AddressLine1,
                            //ADDRESSLINE2 = eqhContactInfo.ResidentialAddress.AddressLine2,
                            CELLPHONE = resCellPhone,
                            //CITY = eqhContactInfo.ResidentialAddress.City,
                            CONTACTINFOID = context.Database.SqlQuery<decimal>("select seq_bs__ems_contact_info.nextval from dual").FirstOrDefault(),
                            //COUNTRY = eqhContactInfo.ResidentialAddress.Country,
                            EMAILADDRESS = eqhContactInfo.EmailAddress,
                            //FAXPHONE = eqhContactInfo.ResidentialAddress.Fax,
                            FIRSTNAME = eqhContactInfo.FirstName,
                            //HOMEPHONE = eqhContactInfo.ResidentialAddress.Phone,
                            LASTNAME = eqhContactInfo.LastName,
                            MIDDLEINITIAL = eqhContactInfo.MiddleName?.Select(c => c.ToString()).FirstOrDefault(),
                            //OFFICEPHONE = eqhContactInfo.BusinessAddress.Phone,
                            //STATE = eqhContactInfo.ResidentialAddress.State,
                            //ZIPCODE = eqhContactInfo.ResidentialAddress.PostalCode
                        };
                        contact.JOBTITLELOOKUPVALUEID = jobLookup;
                        contact.EQUITYHOLDERID = null;
                        contact.RecipientAuthType = (contact.RecipientAuthType == RecipientAuth.Portal) ?
                                                     RecipientAuth.EmailTwoFactor :
                                                     contact.RecipientAuthType;
                    }
                    context.SaveChanges();

                    // TODO WARNING!!! Occasionally, the below code produces a deadlock:
                    // ORA-00060: deadlock detected while waiting for resource
                    // Please fix if you touch this method.

                    result.RecordsChanged +=
                        context.Database.ExecuteSqlCommand(
                            "DELETE FROM EMS_DIVIDEND_TRANSACT WHERE EQUITYHOLDERID = :eqhid AND ISINPREVIEW ='N'", id);
                    // if has seed capital and has been converted, must now remove security issuance before equityholder due to FK references to this table
                    result.RecordsChanged +=
                        context.Database.ExecuteSqlCommand(
                            "DELETE FROM BS__EMS_SECURITY_ISSUE WHERE EQUITYHOLDERID = :eqdid", id);
                    result.RecordsChanged +=
                        context.Database.ExecuteSqlCommand(
                            "DELETE FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :eqhid AND COMPANYID = :companyid",
                            id,
                            companyId);

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    Log.Error(ex, "Failed to delete equityholder id: {EquityHolderId}", id);
                    result.Errors.Add("Database error during delete operation.");
#if DEBUG
                    result.Errors.Add(ex.Message);
#endif
                }
            }

            return result;
        }

        [Trace]
        public ISaveResult BulkUpdate(int companyID, int userId, int roleID, EquityHolderBulkUpdate bo, IEquityHolderValidationRepository equityHolderValidationRepo)
        {
            var result = new SaveResult();

            // if the Role is "ESPP Plan Admin" (roleID = 23)
            if (roleID == 23)
            {
                var CompIDParam = new OracleParameter("InCompanyId", OracleDbType.Int32);
                CompIDParam.Value = companyID;
                var UserIDParam = new OracleParameter("InUserId", OracleDbType.Int32);
                UserIDParam.Value = userId;
                var AsOfDateParam = new OracleParameter("InAsOfDate", OracleDbType.Date);
                AsOfDateParam.Value = bo.AsOfDate.Date;

                List<string> EqhIDs = bo.Ids.ConvertAll<string>(x => x.ToString());
                var EQHIDParam = new OracleParameter("InEqhIDs", OracleDbType.Varchar2);
                EQHIDParam.Direction = ParameterDirection.Input;
                EQHIDParam.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                EQHIDParam.Value = EqhIDs.ToArray();
                EQHIDParam.Size = EqhIDs.Count();
                EQHIDParam.ArrayBindSize = EqhIDs.Select(_ => _.Length).ToArray();
                EQHIDParam.ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, EqhIDs.Count()).ToArray();

                List<string> sKeys = new List<string>();
                foreach (var kvp in bo.Map)
                {
                    sKeys.Add(kvp.Key.ToString());
                }

                var KeysParam = new OracleParameter("InKeys", OracleDbType.Varchar2);
                KeysParam.Direction = ParameterDirection.Input;
                KeysParam.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                KeysParam.Value = bo.Map.Keys.ToArray();
                KeysParam.Size = bo.Map.Keys.Count();
                KeysParam.ArrayBindSize = sKeys.Select(_ => _.Length).ToArray();
                KeysParam.ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, EqhIDs.Count()).ToArray();

                List<string> sValues = new List<string>();
                foreach (var kvp in bo.Map)
                {
                    sValues.Add(kvp.Value);
                }

                var ValuesParam = new OracleParameter("InValues", OracleDbType.Varchar2);
                ValuesParam.Direction = ParameterDirection.Input;
                ValuesParam.CollectionType = OracleCollectionType.PLSQLAssociativeArray;
                ValuesParam.Value = sValues.ToArray();
                ValuesParam.Size = sValues.Count();
                ValuesParam.ArrayBindSize = sValues.Select(_ => _.Length).ToArray();
                ValuesParam.ArrayBindStatus = Enumerable.Repeat(OracleParameterStatus.Success, sValues.Count()).ToArray();

                var parameters = new object[] { CompIDParam, UserIDParam, AsOfDateParam, EQHIDParam, KeysParam, ValuesParam };

                try
                {
                    context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_BULK_UPDATE(" +
                                                       "InCompanyId => :InCompanyId, " +
                                                       "InUserId => :InUserId, " +
                                                       "InAsOfDate => :InAsOfDate, " +
                                                       "InEqhIDs => :InEqhIDs, " +
                                                       "InKeys => :InKeys, " +
                                                       "InValues => :InValues); " +
                                                       "END;", parameters);
                }
                catch (Exception ex)
                {
                    var errResult = new SaveResult();
                    errResult.Errors.Add("There was an error doing the bulk update");
                    Log.Error(ex, "There was an error doing the bulk update");
                    return errResult;
                }
            }
            else
            {
                foreach (var id in bo.Ids)
                {
                    var eqh = FindById(id, companyID, bo.AsOfDate.Date);
                    var updatedEqh = ApplyBulkUpdate(eqh, bo.Map, bo.AsOfDate.Date);

                    if (updatedEqh.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated)
                    {
                        updatedEqh.EquityHolderCompanyInfo.TerminationDate = updatedEqh.EquityHolderCompanyInfo.StatusAsOf;
                    }
                    else
                    {
                        updatedEqh.EquityHolderCompanyInfo.TerminationDate = null;
                        updatedEqh.EquityHolderCompanyInfo.TerminationType = null;
                        updatedEqh.EquityHolderCompanyInfo.TerminationTypeId = null;
                    }

                    var valResult = updatedEqh.Validate(equityHolderValidationRepo);
                    if (!valResult.IsValid)
                    {
                        Log.Error("Validation errors for {EquityHolderCode}: {ValidationErrors}", updatedEqh.EquityHolderCode, valResult.Errors);
                        result.AddError("Validation failed for equityholder code: " + updatedEqh.EquityHolderCode);
                        continue;
                    }
                    try
                    {
                        var tempResult = PersistEquityHolder(updatedEqh, companyID, userId, false);
                        result.RecordsChanged += tempResult.RecordsChanged;
                        foreach (var err in tempResult.Errors)
                        {
                            result.Errors.Add(err);
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Error performing bulk update");
                        result.AddError("Error performing update for equityholder code: " + updatedEqh.EquityHolderCode);
                    }

                }
            }
            return result;
        }

        #region GET EQHD HISTORY
        [Trace]
        public List<DateSensitivePrimitive> GetCompensationSourcesHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.COMPENSATIONSOURCECOUNTRYCODE.Value && y.COMPANYID == companyId).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.COMPENSATIONSOURCECOUNTRYCODE.Value && y.COMPANYID == companyId).Select(y => y.DESCRIPTION),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "--None--";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetCitizenshipHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.CITIZENSHIPCOUNTRYCODE.Value && y.COMPANYID == companyId).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.CITIZENSHIPCOUNTRYCODE.Value && y.COMPANYID == companyId).Select(y => y.DESCRIPTION),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetExerciseTaxTreatmentHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.EXERCISETAXTREATMENTLOOKUPID.Value).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.EXERCISETAXTREATMENTLOOKUPID.Value).Select(y => y.VALUE),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetTaxGroupHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.TAXGROUPLOOKUPID.Value).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.TAXGROUPLOOKUPID.Value).Select(y => y.VALUE),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetHomeCountryHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.HOMECOUNTRYLOOKUPID.Value && y.COMPANYID == companyId).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.HOMECOUNTRYLOOKUPID.Value && y.COMPANYID == companyId).Select(y => y.DESCRIPTION),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetHostCountryHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.HOSTCOUNTRYLOOKUPID.Value && y.COMPANYID == companyId).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.HOSTCOUNTRYLOOKUPID.Value && y.COMPANYID == companyId).Select(y => y.DESCRIPTION),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetExpatriateTaxStatusHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.EXPATRIATETAXSTATUSLOOKUPID.Value).Select(y => y.VALUE),
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.EXPATRIATETAXSTATUSLOOKUPID.Value).Select(y => y.DESCRIPTION),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToList().FirstOrDefault();
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetRelationshipHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.RELATIONSHIPTOCOMPANYCODE,
                AsOfDate = x.ASOFDATE
            });

            var translator = new EquityHolderEnumTranslator();
            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier;
                item.Value = translator.TranslateEquityHolderRelationship(entity.Identifier).GetDescription();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetHireDateHistory(int equityHolderId, int companyId)
        {
            var targetCodes = new string[] { "A", "T" }; // active/term
            var entities =
                context.EMS_EQUITYHOLDER_DATA.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && targetCodes.Contains(x.STATUSCODE) &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            StatusCode = x.STATUSCODE,
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.StatusCode;
                item.Value = entity.AsOfDate.ToString(CultureInfo.InvariantCulture);
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            var condensedList = CondenseAsOfPrimitives(items);
            condensedList.RemoveAll(x => x.Identifier != "A");
            return condensedList;
        }

        [Trace]
        public List<DateSensitivePrimitive> GetTerminationDateHistory(int equityHolderId, int companyId)
        {
            var targetCodes = new string[] { "A", "T" }; // active/term
            var entities =
                context.EMS_EQUITYHOLDER_DATA.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && targetCodes.Contains(x.STATUSCODE) &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            StatusCode = x.STATUSCODE,
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.StatusCode;
                item.Value = entity.AsOfDate.ToString(CultureInfo.InvariantCulture);
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            var condensedList = CondenseAsOfPrimitives(items);
            condensedList.RemoveAll(x => x.Identifier != "T");
            return condensedList;
        }

        [Trace]
        public List<DateSensitivePrimitive> GetTerminationTypeHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.TERMINATIONTYPELOOKUPID,
                Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.TERMINATIONTYPELOOKUPID).Select(y => y.VALUE),
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "" && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetStatusHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                StatusCode = x.STATUSCODE,
                AsOfDate = x.ASOFDATE
            });

            var translator = new EquityHolderEnumTranslator();
            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.StatusCode;
                item.Value = translator.TranslateEquityHolderStatus(entity.StatusCode).GetDescription();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetBlackoutInsiderHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.INSIDER,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                if (entity.Identifier == null) continue;
                item.Identifier = entity.Identifier;
                item.Value = entity.Identifier == "Y" ? "true" : "false";
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetOfficerHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.OFFICERFLAG,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                if (entity.Identifier == null) continue;
                item.Identifier = entity.Identifier;
                item.Value = entity.Identifier == "Y" ? "true" : "false";
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetSection16History(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.SECTION16INSIDER,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier;
                item.Value = entity.Identifier == "Y" ? "true" : "false";
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public DateSensitiveStrongPrimitive<bool> GetLatestAsOf10b51(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var entity = context.EMS_EQUITYHOLDER_DATA
                .Where(x =>
                    x.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId &&
                    x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                    x.ASOFDATE <= asOfDate)
                .OrderByDescending(x => x.ASOFDATE)
                .Select(x => new
                {
                    Identifier = x.FLAG10B51 ?? "N",
                    AsOfDate = x.ASOFDATE
                })
                .FirstOrDefault();

            if (entity == null)
            {
                return new DateSensitiveStrongPrimitive<bool>()
                {
                    AsOfDate = asOfDate,
                    Value = false,
                    Identifier = "N"
                };
            }

            return new DateSensitiveStrongPrimitive<bool>
            {
                Identifier = entity.Identifier,
                AsOfDate = entity.AsOfDate,
                Value = "Y".Equals(entity.Identifier, StringComparison.OrdinalIgnoreCase)
            };
        }

        [Trace]
        public List<DateSensitivePrimitive> GetNamedExecutiveHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.NAMEDEXECUTIVE,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                if (entity.Identifier == null) continue;
                item.Identifier = entity.Identifier;
                item.Value = entity.Identifier == "Y" ? "true" : "false";
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetOver10OwnerHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.OWNERSHIPPERCENT,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                if (entity.Identifier == null) continue;
                item.Identifier = entity.Identifier.ToString();
                item.Value = (entity.Identifier ?? 0) > 10 ? "true" : "false";
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetDirectorHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.DIRECTOR,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                if (entity.Identifier == null) continue;
                item.Identifier = entity.Identifier;
                item.Value = entity.Identifier == "Y" ? "true" : "false";
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetTitleHistory(int equityHolderId, int companyId)
        {
            // title = 7
            var entities =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.LOOKUPCATEGORYID == 7 &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            Identifier = x.LOOKUPID,
                            Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.LOOKUPID).Select(y => y.VALUE),
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "0";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "0" && item.Value == "" && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetDepartmentHistory(int equityHolderId, int companyId)
        {
            // department = 2
            var entities =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.LOOKUPCATEGORYID == 2 &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            Identifier = x.LOOKUPID,
                            Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.LOOKUPID).Select(y => y.VALUE),
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "0";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "0" && item.Value == "" && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetBranchHistory(int equityHolderId, int companyId)
        {
            // branch = 4
            var entities =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.LOOKUPCATEGORYID == 4 &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            Identifier = x.LOOKUPID,
                            Value =
                                context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.LOOKUPID)
                                    .Select(y => y.VALUE),
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "0";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "0" && item.Value == "" && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetSectionHistory(int equityHolderId, int companyId)
        {
            // section = 3
            var entities =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.LOOKUPCATEGORYID == 3 &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            Identifier = x.LOOKUPID,
                            Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.LOOKUPID).Select(y => y.VALUE),
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "0";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "0" && item.Value == "" && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetSubsidiaryHistory(int equityHolderId, int companyId)
        {
            // subsidiary = 23
            var entities =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.LOOKUPCATEGORYID == 23 &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            Identifier = x.LOOKUPID,
                            Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.LOOKUPID).Select(y => y.VALUE),
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "0";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "0" && item.Value == "" && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetAnnualSalaryHistory(int equityHolderId, int companyId)
        {
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
            {
                Identifier = x.ANNUALSALARY,
                AsOfDate = x.ASOFDATE
            });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.ToString(CultureInfo.InvariantCulture);
                item.Value = item.Identifier;
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetTaxEntityCodeHistory(int equityHolderId, int companyId)
        {
            var entities =
                context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                {
                    Identifier = x.EMS_TAX_ENTITY.TAXENTITYCODE,
                    Value = x.EMS_TAX_ENTITY.TAXENTITYDESCRIPTION,
                    AsOfDate = x.ASOFDATE
                });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier;
                item.Value = entity.Value;
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == null && item.Value == null && item.AsOfDate.Year > 1920)
                {
                    continue;
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        [Trace]
        public List<DateSensitivePrimitive> GetExperienceGroupHistory(int equityHolderId, int companyId)
        {
            // experience group = 20
            var entities =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.LOOKUPCATEGORYID == 20 &&
                        x.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => new
                        {
                            Identifier = x.LOOKUPID,
                            Value = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.LOOKUPID).Select(y => y.VALUE),
                            AsOfDate = x.ASOFDATE
                        });

            var items = new List<DateSensitivePrimitive>();
            foreach (var entity in entities.Where(x => x.Identifier != null).ToList())
            {
                var item = new DateSensitivePrimitive();
                item.Identifier = entity.Identifier.HasValue ? entity.Identifier.ToString() : "0";
                item.Value = entity.Value.ToList().FirstOrDefault();
                item.AsOfDate = entity.AsOfDate;

                if (item.Identifier == "0" && item.Value == "" && item.AsOfDate.Year > 1920)
                {
                    item.Identifier = "";
                    item.Value = "";
                }
                items.Add(item);
            }
            return CondenseAsOfPrimitives(items);
        }

        #endregion

        [Trace]
        public List<Address> GetResidenceAddressHistory(int equityHolderId, int companyId)
        {
            var addresses = QueryAddresses(equityHolderId, companyId, AddressType.Residential);
            return addresses;
        }

        [Trace]
        public List<Address> GetBusinessAddressHistory(int equityHolderId, int companyId)
        {
            var addresses = QueryAddresses(equityHolderId, companyId, AddressType.Work);
            return addresses;
        }

        [Trace]
        public List<CompensationEntry> GetCompensationHistory(int equityHolderId, int companyId)
        {
            var entities =
                context.EMS_EQUITYHOLDER_YTD_COMP.Where(
                    x => x.EQUITYHOLDERID == equityHolderId && x.COMPANYID == companyId).OrderByDescending(x => x.TAXYEAR);

            var history = new List<CompensationEntry>();
            bool isMultiCurrencyEnabled = _featureRepo.IsMulticurrencyEnabled(companyId);
            foreach (var entity in entities.ToList())
            {
                var entry = new CompensationEntry();
                entry.TaxYear = entity.TAXYEAR.ToInt();
                entry.Amount = entity.AMOUNT ?? 0;
                entry.SupplementalAmount = entity.SUPPLEMENTALAMOUNT;
                if (isMultiCurrencyEnabled)
                {
                    entry.CompensationCurrency = entity.COMPENSATIONCURRENCY;
                }
                history.Add(entry);
            }
            return history;
        }

        [Trace]
        public ISaveResult SetCompensationEntry(int companyId, CompensationEntry compEntry, int equityHolderId)
        {
            var entity =
                context.EMS_EQUITYHOLDER_YTD_COMP.FirstOrDefault(
                    x =>
                        x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == compEntry.TaxYear);
            if (entity == null)
            {
                entity = new EMS_EQUITYHOLDER_YTD_COMP();
                entity.EQUITYHOLDERID = equityHolderId;
                entity.COMPANYID = companyId;
                entity.TAXYEAR = compEntry.TaxYear;
                context.EMS_EQUITYHOLDER_YTD_COMP.Add(entity);
            }
            entity.AMOUNT = compEntry.Amount;
            entity.SUPPLEMENTALAMOUNT = compEntry.SupplementalAmount;
            if (_featureRepo.IsMulticurrencyEnabled(companyId))
            {
                entity.COMPENSATIONCURRENCY = compEntry.CompensationCurrency;
            }

            var result = new SaveResult();
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to save compensation entry");
                result.AddError("Unable to save compensation entry");
            }
            return result;
        }

        #region UPDATE EQHD DATA 

        [Trace]
        public ISaveResult UpdateBlackoutInsiderHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId)
        {
            return UpdateBoolColumn(equityHolderId, companyId, asOfDate, value, "INSIDER", userId);
        }

        [Trace]
        public ISaveResult UpdateOfficerHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId)
        {
            return UpdateBoolColumn(equityHolderId, companyId, asOfDate, value, "OFFICERFLAG", userId);
        }

        [Trace]
        public ISaveResult UpdateSection16History(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId)
        {
            return UpdateBoolColumn(equityHolderId, companyId, asOfDate, value, "SECTION16INSIDER", userId);
        }

        [Trace]
        public ISaveResult UpdateNamedExecutiveHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId)
        {
            return UpdateBoolColumn(equityHolderId, companyId, asOfDate, value, "NAMEDEXECUTIVE", userId);
        }

        [Trace]
        public ISaveResult UpdateDirectorHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId)
        {
            return UpdateBoolColumn(equityHolderId, companyId, asOfDate, value, "DIRECTOR", userId);
        }

        [Trace]
        public ISaveResult UpdateOver10OwnerHistory(int equityHolderId, int companyId, DateTime asOfDate, bool value, int userId)
        {
            return UpdateBoolColumn(equityHolderId, companyId, asOfDate, value, "OWNERSHIPPERCENT", userId, true);
        }

        /// <summary>
        /// generic method to update a boolean column
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="companyId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="value"></param>
        /// <param name="inProp"></param>
        /// <param name="useDecimalCol"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult UpdateBoolColumn(int equityHolderId, int companyId, DateTime asOfDate, bool value, string inProp, int userId, bool asDecimal = false)
        {
            var result = new SaveResult();
            try
            {
                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                                .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                                .OrderBy(x => x.ASOFDATE)
                                                .ToList();
                var prevEntityRow = new EMS_EQUITYHOLDER_DATA();
                var property = prevEntityRow.GetType().GetProperty(inProp);
                foreach (var item in sortedEntities.Select((entity, i) => new { i, entity }))
                {
                    var currEntityRow = item.entity;
                    var currValue = property.GetValue(currEntityRow, null) as string;
                    var prevValue = property.GetValue(prevEntityRow, null) as string;

                    if (item.i == 0)
                    {
                        property.SetValue(prevEntityRow, currValue, null);

                        if (!asDecimal)
                            property.SetValue(currEntityRow, value ? "Y" : "N", null);
                        else
                            property.SetValue(currEntityRow, value ? 10.5m : 0, null);
                        currEntityRow.LASTMODUSERID = userId;
                        currEntityRow.LASTMODDATETIME = DateTime.Now;

                        continue;
                    }
                    var hasRollFwd = prevValue == currValue || currValue == null;
                    if (!hasRollFwd)
                        break;

                    if (!asDecimal)
                        property.SetValue(currEntityRow, value ? "Y" : "N", null);
                    else
                        property.SetValue(currEntityRow, value ? 10.5m : 0, null);
                    currEntityRow.LASTMODUSERID = userId;
                    currEntityRow.LASTMODDATETIME = DateTime.Now;
                }
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating {EquityHolderPropertyName} column for equity holder {EquityHolderId}", inProp, equityHolderId);
                result.AddError("Unable to update" + inProp + " column.");
            }

            CleanDuplicateAsOfDateRecords(equityHolderId);

            return result;
        }

        [Trace]
        public ISaveResult UpdateHomeCountryHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.Country, "HOMECOUNTRYLOOKUPID", userId);
        }

        [Trace]
        public ISaveResult UpdateCompensationSourceHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.Country, "COMPENSATIONSOURCECOUNTRYCODE", userId);
        }

        [Trace]
        public ISaveResult UpdateCitizenshipHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.Country, "CITIZENSHIPCOUNTRYCODE", userId);
        }

        [Trace]
        public ISaveResult UpdateTaxGroupHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.TaxGroup, "TAXGROUPLOOKUPID", userId);
        }

        [Trace]
        public ISaveResult UpdateExerciseTaxTreatmentHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.ExerciseTaxTreatment, "EXERCISETAXTREATMENTLOOKUPID", userId);
        }

        [Trace]
        public ISaveResult UpdateHostCountryHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.Country, "HOSTCOUNTRYLOOKUPID", userId);
        }

        [Trace]
        public ISaveResult UpdateExpatriateTaxStatusHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            return UpdateLookupColumn(equityHolderId, companyId, lookupId, asOfDate, LookupCategory.ExpatriateTaxStatus, "EXPATRIATETAXSTATUSLOOKUPID", userId);
        }

        /// <summary>
        /// generic method to update eqhd given a column and lookupcategory
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="companyId"></param>
        /// <param name="lookupId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="lookup"></param>
        /// <param name="inProp"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult UpdateLookupColumn(int equityHolderId, int companyId, int lookupId, DateTime asOfDate, LookupCategory lookup, string inProp, int userId)
        {
            var result = new SaveResult();

            try
            {
                var id = context.BS__LOOKUP_VALUES.FirstOrDefault(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)lookup && x.LOOKUPID == lookupId)?.LOOKUPID;
                if (!id.HasValue)
                {
                    //why was this not found!?
                    if (!inProp.Equals("COMPENSATIONSOURCECOUNTRYCODE")) id = lookupId;
                    //result.AddError("Unable to update " + inProp + " history");
                    //return result;
                }

                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                                .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                                .OrderBy(x => x.ASOFDATE)
                                                .ToList();

                var preEntityRow = new EMS_EQUITYHOLDER_DATA();
                var property = preEntityRow.GetType().GetProperty(inProp);
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    var currentEntityRow = item.value;
                    var currentValue = (decimal?)property.GetValue(currentEntityRow, null);
                    var prevValue = (decimal?)property.GetValue(preEntityRow, null);

                    if (item.i == 0)
                    {
                        property.SetValue(preEntityRow, currentValue, null);
                        property.SetValue(currentEntityRow, id);

                        currentEntityRow.LASTMODDATETIME = DateTime.Now;
                        currentEntityRow.LASTMODUSERID = userId;
                    }
                    else
                    {
                        var hasRollFwd = prevValue == currentValue || currentValue == null;
                        if (!hasRollFwd)
                            break;

                        property.SetValue(currentEntityRow, id, null);
                    }
                }
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating {EquityHolderPropertyName} history for equity holder {EquityHolderId}", inProp, equityHolderId);
                result.AddError("Unable to update " + inProp + " history");
            }

            CleanDuplicateAsOfDateRecords(equityHolderId);
            return result;
        }
        #endregion

        [Trace]
        public ISaveResult UpdateRelationshipHistory(int equityHolderId, int companyId, DateTime asOfDate, EquityHolderRelationship relationship, int userId)
        {
            var result = new SaveResult();
            try
            {
                // verify that the code is good
                var translator = new EquityHolderEnumTranslator();
                var code = translator.TranslateEquityHolderRelationship(relationship);

                // Change Relationship of surrounding to match new one so no old records get displayed erroneously 
                var prevEntity = context.EMS_EQUITYHOLDER_DATA.First(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);

                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                                .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate.Date && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                                .OrderBy(x => x.ASOFDATE)
                                                .ToList();

                var prevValue = prevEntity.RELATIONSHIPTOCOMPANYCODE;
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    if (item.value.RELATIONSHIPTOCOMPANYCODE == prevValue || item.value.RELATIONSHIPTOCOMPANYCODE == null)
                    {
                        item.value.RELATIONSHIPTOCOMPANYCODE = code;
                        continue;
                    }

                    break;
                }

                // Set new relationship code
                prevEntity.RELATIONSHIPTOCOMPANYCODE = code;
                prevEntity.LASTMODDATETIME = DateTime.Now;
                prevEntity.LASTMODUSERID = userId;
                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating relationship history");
                result.AddError("Unable to update relationship history");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateHireDateHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                if (entity == null)
                {
                    entity =
                        context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(
                            x =>
                                x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_DATA.Where(y => y.ASOFDATE <= asOfDate && y.EQUITYHOLDERID == equityHolderId && y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE));
                    if (entity == null)
                    {
                        throw new NullReferenceException("No data found to update for hire date for equityholder " + equityHolderId);
                    }
                    entity.ASOFDATE = asOfDate;
                    entity.STATUSCODE = "A";
                    context.EMS_EQUITYHOLDER_DATA.Add(entity);
                }
                else
                {
                    entity.STATUSCODE = "A";
                }

                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating hire date");
                result.AddError("Unable to update hire date");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateTerminationDateHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                if (entity == null)
                {
                    entity =
                        context.EMS_EQUITYHOLDER_DATA.AsNoTracking().FirstOrDefault(
                            x =>
                                x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                                x.ASOFDATE ==
                                context.EMS_EQUITYHOLDER_DATA.Where(y => y.ASOFDATE <= asOfDate && y.EQUITYHOLDERID == equityHolderId && y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE));
                    if (entity == null)
                    {
                        throw new NullReferenceException("No data found to update for hire date for equityholder " + equityHolderId);
                    }
                    entity.ASOFDATE = asOfDate;
                    entity.STATUSCODE = "T";
                    context.EMS_EQUITYHOLDER_DATA.Add(entity);
                }
                else
                {
                    entity.STATUSCODE = "T";
                }
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating termination date");
                result.AddError("Unable to update termination date");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateTerminationTypeHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_DATA.First(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    entity.TERMINATIONTYPELOOKUPID = null;
                }
                else
                {
                    entity.TERMINATIONTYPELOOKUPID = newIdentifier.ToInt();
                }
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating termination type history");
                result.AddError("Unable to update termination type history");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateStatusHistory(int equityHolderId, int companyId, DateTime asOfDate, EquityHolderStatus status, int userId)
        {
            var result = new SaveResult();
            try
            {
                // verify that the code is good
                var translator = new EquityHolderEnumTranslator();
                var code = translator.TranslateEquityHolderStatus(status);
                var firstEntity = context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);

                if (firstEntity == null || firstEntity.STATUSCODE == code)
                {
                    firstEntity = context.EMS_EQUITYHOLDER_DATA.First(x => x.EQUITYHOLDERID == equityHolderId
                                    && x.ASOFDATE <= context.EMS_EQUITYHOLDER_DATA.Where(y => y.EQUITYHOLDERID == equityHolderId).Min(y => y.ASOFDATE));
                    var entityList = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId).OrderBy(x => x.ASOFDATE).ToList();
                    var earliestAsOfDate = asOfDate;

                    // check earliest asofdate for grants, warrants, and securities issued to eqh
                    var awardEnumTranslator = new AwardEnumTranslator();
                    var grantCancCode = awardEnumTranslator.TranslateGrantStatus(GrantStatus.Cancelled);
                    var grantReplCode = awardEnumTranslator.TranslateGrantStatus(GrantStatus.Replaced);
                    var transactionEnumTranslator = new TransactionEnumTranslator();
                    var warrantCancCode = transactionEnumTranslator.TranslateWarrantStatus(WarrantStatus.Cancelled);
                    var securityEnumTranslator = new SecurityEnumTranslator();
                    var securityCancCode = securityEnumTranslator.TranslateIssueStatus(IssueStatus.Cancelled);

                    var grantEntity = context.BS__EMS_OPTION_GRANTS.FirstOrDefault(x =>
                        x.EQUITYHOLDERID == equityHolderId && x.COMPANYID == companyId && x.STATUS != grantCancCode && x.STATUS != grantReplCode
                        && x.GRANTDATE < asOfDate)?.GRANTDATE;
                    var awardEntity = context.EMS_RS_AWARDS.FirstOrDefault(x =>
                        x.EQUITYHOLDERID == equityHolderId && x.COMPANYID == companyId && x.STATUS != grantCancCode
                        && x.AWARDDATE < asOfDate)?.AWARDDATE;
                    var warrantEntity = context.BS__EMS_WARRANTS.FirstOrDefault(x =>
                        x.EQUITYHOLDERID == equityHolderId && x.COMPANYID == companyId && x.STATUS != warrantCancCode
                        && x.ISSUEDATE < asOfDate)?.ISSUEDATE;
                    var securityEntity = context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(x =>
                        x.EQUITYHOLDERID == equityHolderId && x.COMPANYID == companyId && x.STATUS != securityCancCode
                        && x.ISSUEDATE < asOfDate)?.ISSUEDATE;

                    //verify asofdate is before any other status asofdate
                    if (entityList.Count > 1 && asOfDate >= entityList[1].ASOFDATE)
                    {
                        //return error that the date cannot be after the next.ASOFDATE here
                        Log.Error("Hire date cannot be on or later than any other participant data as of date {AsOfDate:d}", entityList[1].ASOFDATE);
                        result.AddError("Hire date cannot be on or later than any other participant data as of date " + entityList[1].ASOFDATE.ToShortDateString());
                        earliestAsOfDate = entityList[1].ASOFDATE <= earliestAsOfDate ? entityList[1].ASOFDATE.AddDays(-1) : earliestAsOfDate;
                    }
                    if ((grantEntity.HasValue && grantEntity.Value < asOfDate) || (awardEntity.HasValue && awardEntity.Value < asOfDate))
                    {
                        if (grantEntity.HasValue)
                        {
                            Log.Error("Grants were issued to this user on {GrantDate:d}. Hire date must be prior to this transaction.", grantEntity.Value);
                            result.AddError("Grants were issued to this user on " + grantEntity.Value.ToShortDateString() + ". Hire date must be prior to this transaction.");
                        }
                        if (awardEntity.HasValue)
                        {
                            Log.Error("Grants were issued to this user on {GrantDate:d}. Hire date must be prior to this transaction.", awardEntity.Value);
                            result.AddError("Grants were issued to this user on " + awardEntity.Value.ToShortDateString() + ". Hire date must be prior to this transaction.");
                        }

                        earliestAsOfDate = grantEntity.HasValue && grantEntity.Value < earliestAsOfDate ? grantEntity.Value : earliestAsOfDate;
                        earliestAsOfDate = awardEntity.HasValue && awardEntity.Value < earliestAsOfDate ? awardEntity.Value : earliestAsOfDate;
                    }

                    if (warrantEntity.HasValue && warrantEntity.Value < asOfDate)
                    {
                        Log.Error("Warrants were issued to this user on {IssueDate:d}. Hire date must be prior to this transaction.", warrantEntity.Value);
                        result.AddError("Warrants were issued to this user on " + warrantEntity.Value.ToShortDateString() + ". Hire date must be prior to this transaction.");
                        earliestAsOfDate = warrantEntity.HasValue && warrantEntity.Value < earliestAsOfDate ? warrantEntity.Value : earliestAsOfDate;
                    }

                    if (securityEntity.HasValue && securityEntity.Value < asOfDate)
                    {
                        Log.Error("Securities were issued to this user on {IssueDate:d}. Hire date must be prior to this transaction.", securityEntity.Value);
                        result.AddError("Securities were issued to this user on " + securityEntity.Value.ToShortDateString() + ". Hire date must be prior to this transaction.");
                        earliestAsOfDate = securityEntity.HasValue && securityEntity.Value < earliestAsOfDate ? securityEntity.Value : earliestAsOfDate;
                    }

                    if (asOfDate <= earliestAsOfDate)
                    {
                        var newEquityHolderDataEntity = context.Entry(firstEntity).CurrentValues.Clone().ToObject() as EMS_EQUITYHOLDER_DATA;
                        context.EMS_EQUITYHOLDER_DATA.Remove(firstEntity);
                        context.SaveChanges();

                        newEquityHolderDataEntity.ASOFDATE = asOfDate;
                        context.EMS_EQUITYHOLDER_DATA.Add(newEquityHolderDataEntity);
                        firstEntity = newEquityHolderDataEntity;
                    }
                    else
                    {
                        Log.Error("Hire date must be on or before {AsOfDate:d}.", earliestAsOfDate);
                        result.AddError("Hire date must be on or before " + earliestAsOfDate.ToShortDateString() + ".");
                    }
                }
                firstEntity.STATUSCODE = code;
                firstEntity.LASTMODUSERID = userId;
                firstEntity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating status code");
                result.AddError("Unable to update status code");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateTitleHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    return DeleteTitleHistory(equityHolderId, companyId, asOfDate);
                }
                // title = 7
                var entity =
                    context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle);
                entity.LOOKUPID = newIdentifier.ToInt();
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating title");
                result.AddError("Unable to update title");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateDepartmentHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    return DeleteDepartmentHistory(equityHolderId, companyId, asOfDate);
                }
                // department = 2
                var entity =
                    context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Department);
                entity.LOOKUPID = newIdentifier.ToInt();
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating department");
                result.AddError("Unable to update department");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateBranchHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    return DeleteBranchHistory(equityHolderId, companyId, asOfDate);
                }
                // branch = 4
                var entity =
                    context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Branch);
                entity.LOOKUPID = newIdentifier.ToInt();
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating branch");
                result.AddError("Unable to update branch");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateSectionHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    return DeleteSectionHistory(equityHolderId, companyId, asOfDate);
                }
                // section = 3
                var entity =
                    context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Section);
                entity.LOOKUPID = newIdentifier.ToInt();
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating section");
                result.AddError("Unable to update section");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateSubsidiaryHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    return DeleteSubsidiaryHistory(equityHolderId, companyId, asOfDate);
                }
                // subsidiary = 23
                var entity =
                    context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode);
                entity.LOOKUPID = newIdentifier.ToInt();
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating subsidiary");
                result.AddError("Unable to update subsidiary");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateAnnualSalaryHistory(int equityHolderId, int companyId, DateTime asOfDate, decimal salary, int userId)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_DATA.First(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                entity.ANNUALSALARY = salary;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating annual salary history");
                result.AddError("Unable to update annual salary history");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateTaxEntityCodeHistory(int equityHolderId, int companyId, DateTime asOfDate, int lookupId, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (lookupId == 0)
                {
                    return DeleteTaxEntityCodeHistory(equityHolderId, companyId, asOfDate);
                }
                var id =
                    context.EMS_TAX_ENTITIES.Where(x => x.COMPANYID == companyId && x.TAXENTITYID == lookupId)
                        .Select(x => x.TAXENTITYID)
                        .First();
                var entity =
                    context.EMS_EQUITYHOLDER_TAX_ENTITIES.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                entity.TAXENTITYID = id;
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating tax entity code history");
                result.AddError("Unable to update tax entity code history");
            }
            return result;


            //EMS_EQUITYHOLDER_TAX_ENTITIES
        }

        [Trace]
        public ISaveResult UpdateExperienceGroupHistory(int equityHolderId, int companyId, DateTime asOfDate, string newIdentifier, int userId)
        {
            var result = new SaveResult();
            try
            {
                if (string.IsNullOrEmpty(newIdentifier) || newIdentifier == "0")
                {
                    return DeleteExperienceGroupHistory(equityHolderId, companyId, asOfDate);
                }
                // experience group = 20
                var entity =
                    context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(
                        x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup);
                entity.LOOKUPID = newIdentifier.ToInt();
                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating experience group");
                result.AddError("Unable to update experience group");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateResidenceAddressHistory(int equityHolderId, int companyId, Address address, int userId)
        {
            var result = new SaveResult();
            try
            {
                UpdateEquityHolderAddress(address, equityHolderId, companyId, userId);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating address");
                result.AddError("Unable to update address");
            }

            return result;
        }

        [Trace]
        public ISaveResult UpdateBusinessAddressHistory(int equityHolderId, int companyId, Address address, int userId)
        {
            var result = new SaveResult();
            try
            {
                UpdateEquityHolderAddress(address, equityHolderId, companyId, userId);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure updating address");
                result.AddError("Unable to update address");
            }

            return result;
        }

        [Trace]
        public ISaveResult DeleteStatusHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId)
        {
            var result = new SaveResult();

            try
            {
                DeleteParticipantHistory(equityHolderId, "D", "STATUSCODE", asOfDate, null, null, userId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting  status item");
                result.AddError("Unable to delete status item");
            }

            return result;
        }

        #region DELETE EQHD 

        #region DELETE EQHD DATA LOOKUPS 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="companyId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="inProp"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult DeleteDataLookup(int equityHolderId, int companyId, DateTime asOfDate, string inProp)
        {
            var result = new SaveResult();
            try
            {
                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                        .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate.Date && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                        .OrderBy(x => x.ASOFDATE)
                                        .ToList();

                var property = sortedEntities.First().GetType().GetProperty(inProp);
                decimal? original = null;
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    var curr = item.value;
                    var currValue = (decimal?)property.GetValue(curr, null);
                    if (item.i == 0)
                    {
                        original = (decimal?)property.GetValue(curr, null);
                        property.SetValue(curr, null, null);
                        continue;
                    }
                    var hasRollFwd = currValue == null || currValue == original;
                    if (!hasRollFwd)
                        break;

                    property.SetValue(curr, null, null);
                }

                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting {EquityHolderPropertyName} item on {AsOfDate} for equity holder {EquityHolderId}", inProp, asOfDate, equityHolderId);
                result.AddError("Unable to delete " + inProp + " item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteCompensationSourceHistory(int equityHolderId, int companyId, DateTime asOfDate, int userId)
        {
            //return DeleteDataLookup(equityHolderId, companyId, asOfDate, "COMPENSATIONSOURCECOUNTRYCODE");

            var result = new SaveResult();

            var p1 = new OracleParameter("in_table_code", "D");
            var p2 = new OracleParameter("in_column_name", "COMPENSATIONSOURCECOUNTRYCODE");
            var p3 = new OracleParameter("in_equityholder_id", equityHolderId);
            var p4 = new OracleParameter("in_asofdate", asOfDate);
            var p5 = new OracleParameter("in_location_type_code", DBNull.Value);
            var p6 = new OracleParameter("in_category_id", 6);
            var p7 = new OracleParameter("in_userid", userId);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7 };

            var sql = @"begin
                          -- Call the procedure
                          pkg_ems_equityholder.sp_ems_delete_value(in_table_code => :in_table_code,
                                                                   in_column_name => :in_column_name,
                                                                   in_equityholder_id => :in_equityholder_id,
                                                                   in_asofdate => :in_asofdate,
                                                                   in_location_type_code => :in_location_type_code,
                                                                   in_category_id => :in_category_id,
                                                                   in_userid => :in_userid);
                        end;";

            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result.RecordsChanged += 1;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to delete compensation source for equityholderId - {EquityHolderId}, asofdate - {AsOfDate}, companyid = {CompanyId}", equityHolderId, asOfDate, companyId);
                result.AddError($"Unable to delete Compensation Source for AsofDate - {asOfDate}");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteCitizenshipHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataLookup(equityHolderId, companyId, asOfDate, "CITIZENSHIPCOUNTRYCODE");
        }

        [Trace]
        public ISaveResult DeleteExerciseTaxTreatmentHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var prevEntity =
                    context.EMS_EQUITYHOLDER_DATA.AsNoTracking().First(x =>
                                x.EQUITYHOLDERID == equityHolderId &&
                                x.ASOFDATE == context.EMS_EQUITYHOLDER_DATA.Where(
                                    y => y.ASOFDATE < asOfDate.Date && y.EQUITYHOLDERID == equityHolderId &&
                                         y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE) && x.EMS_EQUITYHOLDER.COMPANYID == companyId);

                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                                .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate.Date && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                                .OrderBy(x => x.ASOFDATE)
                                                .ToList();
                decimal? prevValue = default;
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    if (item.i == 0)
                    {
                        prevValue = item.value.EXERCISETAXTREATMENTLOOKUPID;
                        item.value.EXERCISETAXTREATMENTLOOKUPID = prevEntity.EXERCISETAXTREATMENTLOOKUPID;
                        continue;
                    }
                    if (item.value.EXERCISETAXTREATMENTLOOKUPID == prevValue || item.value.EXERCISETAXTREATMENTLOOKUPID == null)
                    {
                        item.value.EXERCISETAXTREATMENTLOOKUPID = prevEntity.EXERCISETAXTREATMENTLOOKUPID;
                        continue;
                    }

                    break;
                }

                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting Exercise Tax Treatment item");
                result.AddError("Unable to delete Exercise Tax Treatment item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxGroupHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataLookup(equityHolderId, companyId, asOfDate, "TAXGROUPLOOKUPID");
        }
        
        [Trace]
        public ISaveResult DeleteHomeCountryHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataLookup(equityHolderId, companyId, asOfDate, "HOMECOUNTRYLOOKUPID");
        }

        [Trace]
        public ISaveResult DeleteHostCountryHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataLookup(equityHolderId, companyId, asOfDate, "HOSTCOUNTRYLOOKUPID");
        }

        [Trace]
        public ISaveResult DeleteExpatriateTaxStatusHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataLookup(equityHolderId, companyId, asOfDate, "EXPATRIATETAXSTATUSLOOKUPID");
        }

        [Trace]
        public ISaveResult DeleteTerminationTypeHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataLookup(equityHolderId, companyId, asOfDate, "TERMINATIONTYPELOOKUPID");
        }

        [Trace]
        public ISaveResult DeleteRelationshipHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var prevEntity =
                    context.EMS_EQUITYHOLDER_DATA.AsNoTracking().First(x =>
                                x.EQUITYHOLDERID == equityHolderId &&
                                x.ASOFDATE == context.EMS_EQUITYHOLDER_DATA.Where(
                                    y => y.ASOFDATE < asOfDate.Date && y.EQUITYHOLDERID == equityHolderId &&
                                         y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE) && x.EMS_EQUITYHOLDER.COMPANYID == companyId);

                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                                .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate.Date && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                                .OrderBy(x => x.ASOFDATE)
                                                .ToList();
                var prevValue = "";
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    if (item.i == 0)
                    {
                        prevValue = item.value.RELATIONSHIPTOCOMPANYCODE;
                        item.value.RELATIONSHIPTOCOMPANYCODE = prevEntity.RELATIONSHIPTOCOMPANYCODE;
                    }
                    if (item.value.RELATIONSHIPTOCOMPANYCODE == prevValue || item.value.RELATIONSHIPTOCOMPANYCODE == null)
                    {
                        item.value.RELATIONSHIPTOCOMPANYCODE = prevEntity.RELATIONSHIPTOCOMPANYCODE;
                        continue;
                    }

                    break;
                }

                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting relationship item");
                result.AddError("Unable to delete relationship item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteHireDateHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var recentEntity =
                    context.EMS_EQUITYHOLDER_DATA.AsNoTracking().First(x =>
                                x.EQUITYHOLDERID == equityHolderId &&
                                x.ASOFDATE == context.EMS_EQUITYHOLDER_DATA.Where(
                                    y => y.ASOFDATE < asOfDate.Date && y.EQUITYHOLDERID == equityHolderId &&
                                         y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE) && x.EMS_EQUITYHOLDER.COMPANYID == companyId);

                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                            .Where(x => x.EQUITYHOLDERID == equityHolderId
                                            && x.ASOFDATE == asOfDate.Date
                                            && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                            .OrderBy(x => x.ASOFDATE)
                                            .ToList();

                var previousValue = recentEntity.STATUSCODE;
                var changingValue = "";
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    if (item.i == 0)
                    {
                        changingValue = item.value.STATUSCODE;
                        item.value.STATUSCODE = previousValue;
                        continue;
                    }
                    var hasRollFwd = item.value.STATUSCODE == changingValue || item.value.STATUSCODE == null;
                    if (hasRollFwd)
                        item.value.STATUSCODE = previousValue;
                    else
                        break;
                }

                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting termination date item");
                result.AddError("Unable to delete termination date item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteTerminationDateHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var recentEntity =
                    context.EMS_EQUITYHOLDER_DATA.AsNoTracking().First(x =>
                                x.EQUITYHOLDERID == equityHolderId &&
                                x.ASOFDATE == context.EMS_EQUITYHOLDER_DATA.Where(
                                    y => y.ASOFDATE < asOfDate.Date && y.EQUITYHOLDERID == equityHolderId &&
                                         y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE) && x.EMS_EQUITYHOLDER.COMPANYID == companyId);

                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                            .Where(x => x.EQUITYHOLDERID == equityHolderId
                                            && x.ASOFDATE == asOfDate.Date
                                            && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                            .OrderBy(x => x.ASOFDATE)
                                            .ToList();

                var previousValue = recentEntity.STATUSCODE;
                var changingValue = "";
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    if (item.i == 0)
                    {
                        changingValue = item.value.STATUSCODE;
                        item.value.STATUSCODE = previousValue;
                        continue;
                    }
                    var hasRollFwd = item.value.STATUSCODE == changingValue || item.value.STATUSCODE == null;
                    if (hasRollFwd)
                        item.value.STATUSCODE = previousValue;
                    else
                        break;
                }

                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting termination date item");
                result.AddError("Unable to delete termination date item");
            }
            return result;
        }
        #endregion

        #region DELETE EQHD DATA BOOLS

        /// <summary>
        /// generic method to switch value of a bool column and roll forward the value.
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="companyId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="inProp"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult DeleteDataBools(int equityHolderId, int companyId, DateTime asOfDate, string inProp, bool asDecimal = false)
        {
            var result = new SaveResult();
            try
            {
                var sortedEntities = context.EMS_EQUITYHOLDER_DATA
                                                .Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE >= asOfDate.Date && x.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                                .OrderBy(x => x.ASOFDATE)
                                                .ToList();

                var property = sortedEntities.First().GetType().GetProperty(inProp);
                foreach (var item in sortedEntities.Select((value, i) => new { i, value }))
                {
                    var currentValue = (string)property.GetValue(item.value, null);
                    if (item.i == 0)
                    {
                        if (asDecimal)
                            property.SetValue(item.value, 0, null);
                        else
                            property.SetValue(item.value, "N", null);
                        continue;
                    }
                    var hasRollFwd = (asDecimal ? currentValue != "0" : currentValue == "Y") || currentValue == null;

                    if (!hasRollFwd)
                        break;

                    if (asDecimal)
                        property.SetValue(item.value, 0, null);
                    else
                        property.SetValue(item.value, "N", null);
                }

                result.RecordsChanged = context.SaveChanges();
                CleanDuplicateAsOfDateRecords(equityHolderId);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting insider flag item");
                result.AddError("Unable to delete insider flag item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteBlackoutInsiderHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataBools(equityHolderId, companyId, asOfDate, "INSIDER");
        }

        [Trace]
        public ISaveResult DeleteOfficerHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataBools(equityHolderId, companyId, asOfDate, "OFFICERFLAG");
        }

        [Trace]
        public ISaveResult DeleteSection16History(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataBools(equityHolderId, companyId, asOfDate, "SECTION16INSIDER");
        }

        [Trace]
        public ISaveResult DeleteNamedExecutiveHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataBools(equityHolderId, companyId, asOfDate, "NAMEDEXECUTIVE");
        }

        [Trace]
        public ISaveResult DeleteOver10OwnerHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataBools(equityHolderId, companyId, asOfDate, "OWNERSHIPPERCENT", true);
        }

        [Trace]
        public ISaveResult DeleteDirectorHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            return DeleteDataBools(equityHolderId, companyId, asOfDate, "DIRECTOR");
        }

        #endregion

        #endregion

        [Trace]
        public ISaveResult DeleteTitleHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle);
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting title item");
                result.AddError("Unable to delete title item");
            }
            return result;

            //return DeleteFromLookupTable(LookupCategory.Department, equityHolderId, companyId, asOfDate);
        }

        [Trace]
        public ISaveResult DeleteDepartmentHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Department);
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting department item");
                result.AddError("Unable to delete department item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteBranchHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Branch);
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting branch item");
                result.AddError("Unable to delete branch item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteSectionHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.Section);
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting section item");
                result.AddError("Unable to delete section item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteSubsidiaryHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode);
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting subsidiary item");
                result.AddError("Unable to delete subsidiary item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteAnnualSalaryHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var originalEntity = context.EMS_EQUITYHOLDER_DATA.First(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                var recentEntity =
                    context.EMS_EQUITYHOLDER_DATA.AsNoTracking().First(x =>
                                x.EQUITYHOLDERID == equityHolderId &&
                                x.ASOFDATE == context.EMS_EQUITYHOLDER_DATA.Where(
                                    y => y.ASOFDATE < asOfDate && y.EQUITYHOLDERID == equityHolderId &&
                                         y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                                    .Max(y => y.ASOFDATE) && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                originalEntity.ANNUALSALARY = recentEntity.ANNUALSALARY;

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting annual salary item");
                result.AddError("Unable to delete annual salary item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxEntityCodeHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_TAX_ENTITIES.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId);
                context.EMS_EQUITYHOLDER_TAX_ENTITIES.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting tax entity code item");
                result.AddError("Unable to delete tax entity codep item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteExperienceGroupHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.First(x =>
                            x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate &&
                            x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup);
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Remove(entity);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting experience group item");
                result.AddError("Unable to delete experience group item");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteResidenceAddressHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity =
                    context.EMS_EQUITYHOLDER_LOCATIONS.First(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOCATIONTYPECODE == "R" && x.ASOFDATE == asOfDate.Date);
                context.EMS_EQUITYHOLDER_LOCATIONS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting address");
                result.AddError("Unable to delete address");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteBusinessAddressHistory(int equityHolderId, int companyId, DateTime asOfDate)
        {
            var result = new SaveResult();
            try
            {
                var entity =
                    context.EMS_EQUITYHOLDER_LOCATIONS.First(x => x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                            x.LOCATIONTYPECODE == "W" && x.ASOFDATE == asOfDate.Date);
                context.EMS_EQUITYHOLDER_LOCATIONS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failure deleting address");
                result.AddError("Unable to delete address");
            }
            return result;
        }

        [Trace]
        private void SetStatusFlag(int equityHolderId, DateTime asOfDate, int userId, EquityHolderStatus status, int? termId)
        {

            var data = new EMS_EQUITYHOLDER_DATA();

            if (context.EMS_EQUITYHOLDER_DATA.Any(a => a.EQUITYHOLDERID == equityHolderId))
            {
                data = context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(a => a.EQUITYHOLDERID == equityHolderId && a.ASOFDATE == asOfDate);
            }

            var translator = new EquityHolderEnumTranslator();
            var statusCode = translator.TranslateEquityHolderStatus(status);

            if (data != null && termId.HasValue && statusCode == "T" && data.STATUSCODE == "T" && data.TERMINATIONTYPELOOKUPID == termId) return;

            var userParams = new[]
            {
                new OracleParameter("IN_TABLE_CODE", OracleDbType.Varchar2).Value = "D",
                new OracleParameter("IN_COLUMN_NAME", OracleDbType.Varchar2).Value = "STATUSCODE",
                new OracleParameter("IN_EQUITYHOLDER_ID", OracleDbType.Decimal).Value = equityHolderId,
                new OracleParameter("IN_ASOFDATE", OracleDbType.Decimal).Value = asOfDate.Date,
                new OracleParameter("IN_LOCATION_TYPE_CODE", OracleDbType.Varchar2).Value = DBNull.Value,
                new OracleParameter("IN_CATEGORY_ID", OracleDbType.Decimal).Value = DBNull.Value,
                new OracleParameter("IN_VALUE", OracleDbType.Varchar2).Value = statusCode, // T for terminated
                new OracleParameter("IN_FORFEITUNVESTED", OracleDbType.Decimal).Value = 1,
                new OracleParameter("IN_USERID", OracleDbType.Decimal).Value = userId
            };
            context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_SET_VALUE(IN_TABLE_CODE => :IN_TABLE_CODE,IN_COLUMN_NAME => :IN_COLUMN_NAME,IN_EQUITYHOLDER_ID => :IN_EQUITYHOLDER_ID,IN_ASOFDATE => :IN_ASOFDATE,IN_LOCATION_TYPE_CODE => :IN_LOCATION_TYPE_CODE,IN_CATEGORY_ID => :IN_CATEGORY_ID,IN_VALUE => :IN_VALUE,IN_FORFEITUNVESTED => :IN_FORFEITUNVESTED,IN_USERID => :IN_USERID); END;", userParams);

            if (termId.HasValue)
            {
                userParams = new[]
                {
                    new OracleParameter("IN_TABLE_CODE", OracleDbType.Varchar2).Value = "D",
                    new OracleParameter("IN_COLUMN_NAME", OracleDbType.Varchar2).Value = "TERMINATIONTYPELOOKUPID",
                    new OracleParameter("IN_EQUITYHOLDER_ID", OracleDbType.Decimal).Value = equityHolderId,
                    new OracleParameter("IN_ASOFDATE", OracleDbType.Decimal).Value = asOfDate.Date,
                    new OracleParameter("IN_LOCATION_TYPE_CODE", OracleDbType.Varchar2).Value = DBNull.Value,
                    new OracleParameter("IN_CATEGORY_ID", OracleDbType.Decimal).Value = DBNull.Value,
                    new OracleParameter("IN_VALUE", OracleDbType.Varchar2).Value = termId.ToString(),
                    new OracleParameter("IN_FORFEITUNVESTED", OracleDbType.Decimal).Value = 1,
                    new OracleParameter("IN_USERID", OracleDbType.Decimal).Value = userId
                };
                context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_SET_VALUE(IN_TABLE_CODE => :IN_TABLE_CODE,IN_COLUMN_NAME => :IN_COLUMN_NAME,IN_EQUITYHOLDER_ID => :IN_EQUITYHOLDER_ID,IN_ASOFDATE => :IN_ASOFDATE,IN_LOCATION_TYPE_CODE => :IN_LOCATION_TYPE_CODE,IN_CATEGORY_ID => :IN_CATEGORY_ID,IN_VALUE => :IN_VALUE,IN_FORFEITUNVESTED => :IN_FORFEITUNVESTED,IN_USERID => :IN_USERID); END;", userParams);
            }
        }

        [Trace]
        private SaveEquityHolderResult PersistEquityHolder(EquityHolder equityHolder, int companyId, int userId, bool createNew, bool applyRetirementDatetoAllGrants = false, bool applyTaxRetirementDatetoAllGrants = false)
        {
            var result = new SaveEquityHolderResult();

            //check for min as of date as validation


            using (var trans = context.Database.BeginTransaction())
            {
                EMS_EQUITYHOLDER entity;
                EquityHolder originalModel = null; // used for determining if date sensitive stuff should update. not used for new equityholders.
                bool hireDateChanges = false; // hire dates are handled special for updates
                bool isDOBChanged = false;
                bool isPAValueChanged = false;
                IList<EquityHolderAttributeMappingResult> originalPAM = null;
                IList<EquityHolderAttributeMappingResult> updatedPAM = null;
                if (createNew)
                {
                    entity = new EMS_EQUITYHOLDER();
                    var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_EQUITYHOLDER.NEXTVAL FROM DUAL");
                    entity.EQUITYHOLDERID = key.FirstOrDefault();

                    Log.Debug("Creating new equityholder with id {EquityHolderId}", entity.EQUITYHOLDERID);

                    // make sure no duplicate equityholder code exists
                    var existingCodeCount = context.EMS_EQUITYHOLDERS.Count(x => x.EQUITYHOLDERCODE == equityHolder.EquityHolderCode && x.COMPANYID == companyId);
                    if (existingCodeCount > 0)
                    {
                        result.AddError("Duplicate equityholder code. This must be unique.");
                        return result;
                    }

                    // make sure no duplicate tax ID exists
                    var duplicateTaxId = context.Database.SqlQuery<int>("SELECT 1 FROM EMS_EQUITYHOLDER e WHERE e.COMPANYID = :companyid AND e.taxid=f_encrypt(:taxid)", companyId, equityHolder.TaxID).FirstOrDefault();
                    if (duplicateTaxId != 0)
                    {
                        result.AddError("Duplicate equityholder code. This must be unique.");
                        return result;
                    }
                }
                else
                {
                    entity = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolder.Id && x.COMPANYID == companyId);
                    if (entity == null)
                    {
                        result.AddError("Cannot find equityholder");
                        return result;
                    }

                    Log.Debug("Updating equityholder {EquityHolderId}", entity.EQUITYHOLDERID);

                    originalModel = FindById(entity.EQUITYHOLDERID.ToInt(), companyId, equityHolder.AsOfDate);

                    originalPAM = _paMappingRepo.GetAllEquityHolderAttributesLabels(companyId, entity.EQUITYHOLDERID.ToInt());
                    if (originalModel.EquityHolderCompanyInfo.HireDate.Value.Date != equityHolder.EquityHolderCompanyInfo.HireDate.Value.Date) hireDateChanges = true;

                    if ((originalModel.DateOfBirth.HasValue && !equityHolder.DateOfBirth.HasValue)
                        || (!originalModel.DateOfBirth.HasValue && equityHolder.DateOfBirth.HasValue)
                        || (originalModel.DateOfBirth.HasValue && equityHolder.DateOfBirth.HasValue && (originalModel.DateOfBirth.Value != equityHolder.DateOfBirth.Value)))
                    {
                        isDOBChanged = true;
                    }
                }

                int equityHolderId = entity.EQUITYHOLDERID.ToInt();
                equityHolder.Id = equityHolderId;

                entity.COMPANYID = companyId;
                entity.FIRSTNAME = equityHolder.FirstName;
                entity.MIDDLENAME = equityHolder.MiddleName;
                entity.LASTNAME = equityHolder.LastName;
                entity.OWNERNAME = equityHolder.OwnerName;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.EQUITYHOLDERCODE = equityHolder.EquityHolderCode;
                entity.REFERENCEFIELD = equityHolder.ReferenceField;
                entity.EMAILADDRESS = equityHolder.EmailAddress;
                entity.SECURITYHOLDERGROUP = equityHolder.EquityHolderInfo.SecurityHolderGroup;
                int? secGroupID = ReverseGeneralLookup(equityHolder.EquityHolderInfo.SecurityHolderCategory, LookupCategory.SecurityHolderCategory, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                entity.SECURITYHOLDERCATEGORYID = secGroupID == 0 ? null : secGroupID;
                entity.DERIVEDFROMID = null;
                entity.HOLDERTYPE = null;
                entity.DATEOFBIRTH = equityHolder.DateOfBirth?.Date;
                entity.RETELIGIBILITYDATE = equityHolder.RetirementEligibilityDate?.Date;
                entity.TAXATIONREDATE = equityHolder.TaxationREDate?.Date;
                entity.SUSPENDVESTUPONTERM = equityHolder.EquityHolderCompanyInfo.SuspendAwardVestUponTerm.ToBool() ? "Y" : "N";
                entity.PARTICIPANTCOMMENT = equityHolder.Comments;
                entity.PRECLEARANCEREQD = equityHolder.PreClearanceRequired ? "Y" : "N";
                entity.PROHIBITESPPLONGSHARES = equityHolder.ProhibitEsppLongShares ? "Y" : "N";
                entity.PROHIBITOPTIONLONGSHARES = equityHolder.ProhibitOptionLongShares ? "Y" : "N";
                entity.PROHIBITRSLONGSHARES = equityHolder.ProhibitRsLongShares ? "Y" : "N";
                entity.ACCACTIVATIONSETTING = equityHolder.AccActivationSetting;

                if (createNew) entity.SYSENTRYDATE = DateTime.Now;
                entity.TRANSFERAGENTACCOUNTNUMBER = equityHolder.TransferAgentAccountNumber;
                entity.NICKNAME = equityHolder.NickName;

                if (createNew)
                {
                    // save the initial equityholder so we have an ID to work with
                    try
                    {
                        context.EMS_EQUITYHOLDERS.Add(entity);
                        result.RecordsChanged += context.SaveChanges();
                        Log.Debug("Created new equityholder with id {EquityHolderId}", entity.EQUITYHOLDERID);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save equityholder: {EquityHolderCode}", equityHolder.EquityHolderCode);
                        result.Errors.Add("Database error during save operation.");
#if DEBUG
                        result.Errors.Add(ex.Message);
#endif
                        trans.Rollback();
                        return result;
                    }
                }

                // update beneficiaries
                PersistEquityHolderBeneficiaries(entity, equityHolder, userId, companyId);
                bool retirementEligibilityRuleEnabled = _featureRepo.IsFeatureEnabled(FeatureCode.EnableRetirementEligibilityRule, companyId).Enabled;

                if (retirementEligibilityRuleEnabled && applyRetirementDatetoAllGrants && equityHolder.RetirementEligibilityDate.HasValue)
                {
                    UpdateRetirementEligibilityDatetoAllGrants(equityHolderId, companyId, equityHolder.RetirementEligibilityDate.Value);
                }
                if (retirementEligibilityRuleEnabled && applyTaxRetirementDatetoAllGrants && equityHolder.TaxationREDate.HasValue)
                {
                    UpdateTaxationREdatetoAwards(equityHolderId, companyId, equityHolder.TaxationREDate.Value);
                }
                // update date sensitive things
                UpdateEquityHolderLookups(equityHolder, userId, companyId);


                // update the status flag via stored procedure
                // termination status
                SetStatusFlag(equityHolderId, equityHolder.EquityHolderCompanyInfo.StatusAsOf.Date, userId,
                    equityHolder.EquityHolderCompanyInfo.Status,
                    equityHolder.EquityHolderCompanyInfo.TerminationTypeId);

                //update as of dates
                UpdateEquityHolderData(equityHolder, userId, companyId, hireDateChanges);

                // update addresses
                UpdateEquityHolderAddress(equityHolder.ResidentialAddress, equityHolderId, companyId, userId);
                UpdateEquityHolderAddress(equityHolder.BusinessAddress, equityHolderId, companyId, userId);
                UpdateEquityHolderBrokerData(equityHolder, userId, companyId);
                result = (SaveEquityHolderResult)_paMappingRepo.UpdateEquityHolderAttribute(equityHolder, userId, companyId);
                if (result != null && !result.Successful)
                {
                    trans.Rollback();
                    return result;
                }

                foreach (CompensationEntry comp in equityHolder.CompensationHistory)
                {
                    UpdateCompensationHistory(comp, companyId, equityHolderId);
                }



                try
                {
                    if (retirementEligibilityRuleEnabled)
                    {
                        result.RecordsChanged += context.SaveChanges();

                        if (!createNew)
                        {
                            updatedPAM = _paMappingRepo.GetAllEquityHolderAttributesLabels(companyId, equityHolderId);

                            isPAValueChanged = originalPAM.Join(updatedPAM,
                                   Ori => Ori.AttributeId,
                                   mod => mod.AttributeId,
                                   (Ori, mod) => new
                                   {
                                       originalValue = Ori.Value,
                                       updatedValue = mod.Value
                                   }).Any(PAM => PAM.originalValue != PAM.updatedValue);

                            if (isDOBChanged || hireDateChanges || isPAValueChanged)
                            {
                                CheckRetirementEligibilityWarnings(companyId, result, equityHolderId);
                            }
                        }
                    }

                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();

                    Log.Debug("Saved equityholder {EquityHolderId}", entity.EQUITYHOLDERID);

                    // update the tax ID now that we are sure the equityholder exists in the database
                    context.Database.ExecuteSqlCommand("UPDATE EMS_EQUITYHOLDER SET TaxID = CRYPT(:taxid) WHERE EquityHolderID = :eqhid", equityHolder.TaxID, equityHolder.Id);

                    // update tax entities via sproc. do this after the commit due to table dependencies
                    if (originalModel != null)
                    {
                        if (equityHolder.EquityHolderCompanyInfo.TaxEntityID != originalModel.EquityHolderCompanyInfo.TaxEntityID)
                            if (equityHolder.EquityHolderCompanyInfo.TaxEntityIDAsOf != null)
                                UpdateTaxEntity(equityHolderId, equityHolder.EquityHolderCompanyInfo.TaxEntityIDAsOf.Value.Date, equityHolder.EquityHolderCompanyInfo.TaxEntityID, userId);


                        // update EMS_SSO_FEDERATIONID_MAP record with new equityholdercode
                        if (originalModel.EquityHolderCode != equityHolder.EquityHolderCode)
                        {
                            var providerIds = context.BS__EMS_COMPANIES
                                .Where(x => x.COMPANYID == companyId)
                                .SelectMany(x => x.EMS_SSO_PROVIDER1)
                                .Select(x => x.COMPANYID);
                            foreach (var providerId in providerIds)
                            {
                                var idType = new UserManagementTranslator()
                                    .TranslateSsoFederationMapFieldType(SSOFederationMapFieldType.EquityholderCode);
                                var mapId = context.EMS_SSO_FEDERATIONID_MAP.FirstOrDefault(
                                    x => x.PROVIDERID == providerId
                                    && x.COMPANYID == companyId
                                    && x.FIELDVALUE == originalModel.EquityHolderCode
                                    && x.IDTYPE == idType)?.SSOMAPID;
                                if (mapId.HasValue)
                                {
                                    var map = _userManagementRepository.GetFederationMap(mapId.Value.ToInt());
                                    map.FieldValue = equityHolder.EquityHolderCode;
                                    var createFederationMapResult = _userManagementRepository.CreateFederationMap(map, userId);
                                    result.Add(createFederationMapResult, false);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (equityHolder.EquityHolderCompanyInfo.TaxEntityIDAsOf != null)
                            UpdateTaxEntity(equityHolderId, equityHolder.EquityHolderCompanyInfo.TaxEntityIDAsOf.Value.Date, equityHolder.EquityHolderCompanyInfo.TaxEntityID, userId);
                    }

                    Log.Debug("Updated tax entity for equityholder {EquityHolderId}", entity.EQUITYHOLDERID);

                    result.CreatedEquityHolderId = entity.EQUITYHOLDERID.ToInt();
                    result.CreatedIds.Add(result.CreatedEquityHolderId);
                    result.Beneficiaries = equityHolder.Beneficiaries
                        .Where(x => x.Contact?.Id != default)
                        .Select(x => new Tuple<int, int>(x.Lookup.Id, x.Contact.Id))
                        .ToList();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save equityholder: {EquityHolderCode} ({EquityHolderId})", equityHolder.EquityHolderCode, equityHolder.Id);
                    result.Errors.Add("Database error during save operation.");
#if DEBUG
                    result.Errors.Add(ex.Message);
#endif              
                    trans.Rollback();
                }

                // from old site
                EquityholderCleanup(equityHolderId);
                EquityholderRemoveNulls(equityHolderId);
                EquityholderDuplicateRemoval(equityHolderId);
                if (createNew)
                {
                    UpdateUserLogin("E", companyId, equityHolderId, 2, userId);
                }

            }

            return result;
        }

        private void CheckRetirementEligibilityWarnings(int companyId, SaveEquityHolderResult result, int equityHolderId)
        {
            string failedGrants = _paMappingRepo.GrantUpdateRETaxREDate(equityHolderId, companyId);
            if (!string.IsNullOrWhiteSpace(failedGrants))
            {
                var failedGrantsArr = failedGrants.Split(',').Distinct().ToArray();
                if (failedGrantsArr.Length > 2)
                {
                    string warning = string.Format(ConstantProvider.BlankMultipleReDates, failedGrantsArr[0], failedGrantsArr[1]);
                    result.Warnings.Add(warning);
                }
                else
                {
                    string warning = string.Format(ConstantProvider.BlankReDate, string.Join(", ", failedGrantsArr));
                    result.Warnings.Add(warning);
                }
            }
        }

        [Trace]
        private ISaveResult UpdateCompensationHistory(CompensationEntry compEntry, int companyId, int equityHolderId)
        {
            bool isMultiCurrencyEnabled = _featureRepo.IsMulticurrencyEnabled(companyId);
            var result = new SaveResult();
            var entity =
                context.EMS_EQUITYHOLDER_YTD_COMP.FirstOrDefault(
                    x =>
                        x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId && x.TAXYEAR == compEntry.TaxYear);
            if (entity == null)
            {
                entity = new EMS_EQUITYHOLDER_YTD_COMP();
                entity.EQUITYHOLDERID = equityHolderId;
                entity.COMPANYID = companyId;
                entity.TAXYEAR = compEntry.TaxYear;
                entity.AMOUNT = compEntry.Amount;
                entity.SUPPLEMENTALAMOUNT = compEntry.SupplementalAmount;
                if (isMultiCurrencyEnabled)
                {
                    entity.COMPENSATIONCURRENCY = compEntry.CompensationCurrency;
                }
                context.EMS_EQUITYHOLDER_YTD_COMP.Add(entity);

                try
                {
                    result.RecordsChanged = context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to save compensation entry");
                    result.AddError("Unable to save compensation entry");
                }
            }
            else
            {
                //Tax Year info Already exists
                //Log.Error(ex, "Compensation for the Tax year already exists");
                //result.AddError("Compensation for the Tax year already exists");
            }

            return result;
        }

        [Trace]
        private void UpdateEquityHolderBrokerData(EquityHolder equityHolder, int userId, int companyId)
        {
            if (equityHolder.EquityHolderBrokerData != null && equityHolder.EquityHolderBrokerData.UserCodes.Any())
            {
                var code = context.EMS_OPTIONEE_USER_CODES.FirstOrDefault(a => a.EQUITYHOLDERID == equityHolder.Id);
                if (code == null)
                {
                    code = new EMS_OPTIONEE_USER_CODES { EQUITYHOLDERID = equityHolder.Id };
                    context.EMS_OPTIONEE_USER_CODES.Add(code);
                }

                equityHolder.EquityHolderBrokerData.UserCodes.ForEach(userCode =>
                {
                    switch (userCode.ObjectKey)
                    {
                        case "USERCODE1":
                            code.USERCODE1 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE2":
                            code.USERCODE2 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE3":
                            code.USERCODE3 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE4":
                            code.USERCODE4 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE5":
                            code.USERCODE5 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE6":
                            code.USERCODE6 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE7":
                            code.USERCODE7 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE8":
                            code.USERCODE8 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE9":
                            code.USERCODE9 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE10":
                            code.USERCODE10 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        case "USERCODE11":
                            code.USERCODE11 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                        default:
                            code.USERCODE12 = UpdateEquityHolderBrokerUserCode(userCode);
                            break;
                    }
                });

                code.LASTMODDATETIME = DateTime.Now;
                code.LASTMODUSERID = userId;

            }
        }

        [Trace]
        private string UpdateEquityHolderBrokerUserCode(UserCodes userCode)
        {
            string result = null;
            switch (userCode.ControlType)
            {
                case "checkbox":
                    result = userCode.CheckboxValueFromCode.ToString().ToLower();
                    break;
                case "text":
                default:
                    result = userCode.ValueFromCode;
                    break;
            }
            return result;
        }

        [Trace]
        private void UpdateEquityHolderLookups(EquityHolder equityHolder, int userId, int companyId)
        {
            // if we don't have the original model, then this is a new one. if we do have the original and nothing changed, do nothing
            if (!string.IsNullOrEmpty(equityHolder.EquityHolderCompanyInfo.Department))
            {
                if (equityHolder.EquityHolderCompanyInfo.DepartmentAsOf != null)
                {
                    var existingLookup = GetEquityHolderLookup(equityHolder.Id, LookupCategory.Department, equityHolder.EquityHolderCompanyInfo.DepartmentAsOf.Value.Date);
                    if (existingLookup == null)
                    {
                        var lookup = CreateEquityholderLookupCategory(equityHolder.Id, userId, equityHolder.EquityHolderCompanyInfo.DepartmentAsOf.Value.Date,
                            equityHolder.EquityHolderCompanyInfo.Department, LookupCategory.Department, companyId, true);
                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Add(lookup);
                    }
                    else
                    {
                        int? departmentId = ReverseGeneralLookup(equityHolder.EquityHolderCompanyInfo.Department, LookupCategory.Department, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                        existingLookup.LOOKUPID = departmentId == 0 ? null : departmentId;
                    }
                }
            }
            if (!string.IsNullOrEmpty(equityHolder.EquityHolderCompanyInfo.Title))
            {
                if (equityHolder.EquityHolderCompanyInfo.TitleAsOf != null)
                {
                    var existingLookup = GetEquityHolderLookup(equityHolder.Id, LookupCategory.JobTitle, equityHolder.EquityHolderCompanyInfo.TitleAsOf.Value.Date);
                    if (existingLookup == null)
                    {
                        var lookup = CreateEquityholderLookupCategory(equityHolder.Id, userId,
                            equityHolder.EquityHolderCompanyInfo.TitleAsOf.Value.Date,
                            equityHolder.EquityHolderCompanyInfo.Title, LookupCategory.JobTitle, companyId, true);
                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Add(lookup);
                    }
                    else
                    {
                        int? titleId = ReverseGeneralLookup(equityHolder.EquityHolderCompanyInfo.Title, LookupCategory.JobTitle, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                        existingLookup.LOOKUPID = titleId == 0 ? null : titleId;
                    }
                }
            }
            if (!string.IsNullOrEmpty(equityHolder.EquityHolderCompanyInfo.Section))
            {
                if (equityHolder.EquityHolderCompanyInfo.SectionAsOf != null)
                {
                    var existingLookup = GetEquityHolderLookup(equityHolder.Id, LookupCategory.Section, equityHolder.EquityHolderCompanyInfo.SectionAsOf.Value.Date);
                    if (existingLookup == null)
                    {
                        var lookup = CreateEquityholderLookupCategory(equityHolder.Id, userId, equityHolder.EquityHolderCompanyInfo.SectionAsOf.Value.Date,
                            equityHolder.EquityHolderCompanyInfo.Section, LookupCategory.Section, companyId, true);
                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Add(lookup);
                    }
                    else
                    {
                        int? sectionId = ReverseGeneralLookup(equityHolder.EquityHolderCompanyInfo.Section, LookupCategory.Section, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                        existingLookup.LOOKUPID = sectionId == 0 ? null : sectionId;
                    }
                }
            }
            if (!string.IsNullOrEmpty(equityHolder.EquityHolderCompanyInfo.Subsidiary))
            {
                if (equityHolder.EquityHolderCompanyInfo.SubsidiaryAsOf != null)
                {
                    var existingLookup = GetEquityHolderLookup(equityHolder.Id, LookupCategory.SubsidiaryCode, equityHolder.EquityHolderCompanyInfo.SubsidiaryAsOf.Value.Date);
                    if (existingLookup == null)
                    {
                        var lookup = CreateEquityholderLookupCategory(equityHolder.Id, userId, equityHolder.EquityHolderCompanyInfo.SubsidiaryAsOf.Value.Date,
                        equityHolder.EquityHolderCompanyInfo.Subsidiary, LookupCategory.SubsidiaryCode, companyId, true);
                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Add(lookup);
                    }
                    else
                    {
                        int? subsidId = ReverseGeneralLookup(equityHolder.EquityHolderCompanyInfo.Subsidiary, LookupCategory.SubsidiaryCode, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                        existingLookup.LOOKUPID = subsidId == 0 ? null : subsidId;
                    }
                }
            }
            if (!string.IsNullOrEmpty(equityHolder.EquityHolderCompanyInfo.ExperienceGroup))
            {
                if (equityHolder.EquityHolderCompanyInfo.ExperienceGroupAsOf != null)
                {
                    var existingLookup = GetEquityHolderLookup(equityHolder.Id, LookupCategory.ExperienceGroup, equityHolder.EquityHolderCompanyInfo.ExperienceGroupAsOf.Value.Date);
                    if (existingLookup == null)
                    {
                        var lookup = CreateEquityholderLookupCategory(equityHolder.Id, userId, equityHolder.EquityHolderCompanyInfo.ExperienceGroupAsOf.Value.Date,
                        equityHolder.EquityHolderCompanyInfo.ExperienceGroup, LookupCategory.ExperienceGroup, companyId, true);
                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Add(lookup);
                    }
                    else
                    {
                        int? expId = ReverseGeneralLookup(equityHolder.EquityHolderCompanyInfo.ExperienceGroup, LookupCategory.ExperienceGroup, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                        existingLookup.LOOKUPID = expId == 0 ? null : expId;
                    }
                }
            }
            if (!string.IsNullOrEmpty(equityHolder.EquityHolderCompanyInfo.Branch))
            {
                if (equityHolder.EquityHolderCompanyInfo.BranchAsOf != null)
                {
                    var existingLookup = GetEquityHolderLookup(equityHolder.Id, LookupCategory.Branch, equityHolder.EquityHolderCompanyInfo.BranchAsOf.Value.Date);
                    if (existingLookup == null)
                    {
                        var lookup = CreateEquityholderLookupCategory(equityHolder.Id, userId, equityHolder.EquityHolderCompanyInfo.BranchAsOf.Value.Date,
                        equityHolder.EquityHolderCompanyInfo.Branch, LookupCategory.Branch, companyId, true);
                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Add(lookup);
                    }
                    else
                    {
                        int? branchId = ReverseGeneralLookup(equityHolder.EquityHolderCompanyInfo.Branch, LookupCategory.Branch, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                        existingLookup.LOOKUPID = branchId == 0 ? null : branchId;
                    }
                }
            }
            context.SaveChanges();
        }

        [Trace]
        private int PersistEquityHolderBeneficiaries(EMS_EQUITYHOLDER EQUITYHOLDER, EquityHolder equityHolder, int userId, int companyId)
        {
            // CompanyContactService implements similar functionality, but does not provide a capability to run inside
            // a transaction. Have to recreate the same logic here... :(
            var result = 0;
            foreach (var beneficiary in equityHolder.Beneficiaries)
            {
                result += PersistEquityHolderBeneficiary(beneficiary, equityHolder.Id, userId, companyId);
            }
            return result;
        }

        [Trace]
        public int PersistEquityHolderBeneficiary(EquityHolderBeneficiary beneficiary, int equityholderid, int userId, int companyId)
        {
            // CompanyContactService implements similar functionality, but does not provide a capability to run inside
            // a transaction. Have to recreate the same logic here... :(
            var result = 0;
            var COMPANY_CONTACT = context.COMPANY_CONTACT
                .Where(x => x.COMPANYID == companyId && x.ID == beneficiary.Contact.Id)
                .Include(x => x.ContactInfo)
                .FirstOrDefault();

            if (COMPANY_CONTACT == null)
            {
                // ignore inactive beneficiary when creating a new
                if (!beneficiary.Contact.IsActive) return result;

                // create new 
                COMPANY_CONTACT = context.COMPANY_CONTACT.Add(new COMPANY_CONTACT()
                {
                    ID = context.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                    COMPANYID = companyId,
                    LASTMODIFIEDDATE = DateTime.Now,
                    LASTMODIFIEDUSERID = userId,
                    ISACTIVE = beneficiary.Contact.IsActive ? "Y" : "N",
                    RecipientAuthType = beneficiary.Contact.AuthType,
                    ContactInfo = new BS__EMS_CONTACT_INFO()
                    {
                        CONTACTINFOID = context.Database.SqlQuery<decimal>("select seq_bs__ems_contact_info.nextval from dual").FirstOrDefault(),
                        EMAILADDRESS = beneficiary.Contact.Email,
                        FIRSTNAME = beneficiary.Contact.FirstName,
                        LASTNAME = beneficiary.Contact.LastName,
                        CELLPHONE = beneficiary.Contact.Phone,
                        LASTMODUSERID = userId,
                        COMPANYID = companyId,
                    },
                });

                result += context.SaveChanges();
                beneficiary.Contact.Id = (int)COMPANY_CONTACT.ID;

                var EQUITYHOLDER = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == equityholderid && x.COMPANYID == companyId);
                EQUITYHOLDER.EQUITYHOLDER_COMPANY_CONTACTS.Add(new EQUITYHOLDER_COMPANY_CONTACT()
                {
                    EQUITYHOLDERID = equityholderid,
                    COMPANYCONTACTID = COMPANY_CONTACT.ID,
                    LOOKUPID = beneficiary.Lookup.Id,
                });
            }
            else
            {
                // update existing
                COMPANY_CONTACT.LASTMODIFIEDDATE = DateTime.Now;
                COMPANY_CONTACT.LASTMODIFIEDUSERID = userId;
                COMPANY_CONTACT.ISACTIVE = beneficiary.Contact.IsActive ? "Y" : "N";
                COMPANY_CONTACT.ContactInfo.FIRSTNAME = beneficiary.Contact.FirstName;
                COMPANY_CONTACT.ContactInfo.LASTNAME = beneficiary.Contact.LastName;
                COMPANY_CONTACT.ContactInfo.CELLPHONE = beneficiary.Contact.Phone;
                COMPANY_CONTACT.ContactInfo.EMAILADDRESS = beneficiary.Contact.Email;
                COMPANY_CONTACT.RecipientAuthType = beneficiary.Contact.AuthType;
            }

            result += context.SaveChanges();
            return result;
        }

        [Trace]
        private void UpdateEquityHolderData(EquityHolder equityHolder, int userId, int companyId, bool updateHireDate)
        {
            var translator = new EquityHolderEnumTranslator();
            var rollForward = new EMS_EQUITYHOLDER_DATA();
            rollForward.ANNUALSALARY = -2;

            var receivedAsOfDates = equityHolder.GetUniqueAsOfDates().ToList();
            // get all asofDates from table and concat to uniqueasofdates
            var existingAsOfDates = context.EMS_EQUITYHOLDER_DATA.Where(y => y.EQUITYHOLDERID == equityHolder.Id && y.EMS_EQUITYHOLDER.COMPANYID == companyId).Select(x => x.ASOFDATE).ToList();
            var asOfDates = receivedAsOfDates.Concat(existingAsOfDates).Distinct().OrderBy(x => x).ToList();

            DateTime minDate = asOfDates.Min().Date;
            var priorEntity = context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolder.Id && x.ASOFDATE == context.EMS_EQUITYHOLDER_DATA.Where(
                    y => y.ASOFDATE < minDate && y.EQUITYHOLDERID == equityHolder.Id &&
                         y.EMS_EQUITYHOLDER.COMPANYID == companyId)
                    .Max(y => y.ASOFDATE));

            if (priorEntity == null)
            {
                // stage initial data if new
                priorEntity = new EMS_EQUITYHOLDER_DATA();
                priorEntity.RELATIONSHIPTOCOMPANYCODE = "E";
                priorEntity.STATUSCODE = "A";
                priorEntity.ASOFDATE = minDate;
                priorEntity.NAMEDEXECUTIVE = "N";
                priorEntity.INSIDER = "N";
                priorEntity.DIRECTOR = "N";
                priorEntity.OWNERSHIPPERCENT = 0;
                priorEntity.OFFICERFLAG = "N";
                priorEntity.ANNUALSALARY = 0;
                priorEntity.SECTION16INSIDER = "N";
                priorEntity.EXPATRIATETAXSTATUSLOOKUPID = 0;
                priorEntity.EXERCISETAXTREATMENTLOOKUPID = 9;
                priorEntity.TERMINATIONTYPELOOKUPID = null;
                priorEntity.LASTMODUSERID = userId;
                priorEntity.LASTMODDATETIME = DateTime.Now;
                priorEntity.FLAG10B51 = "N";
            }
            foreach (var asOfDate in asOfDates)
            {

                var existingEntity = context.EMS_EQUITYHOLDER_DATA.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolder.Id && x.ASOFDATE == asOfDate.Date);

                //commenting out so we can control the insertion of the termination (and not the faulty sproc on setstatus function)
                //if (existingEntity == null &&
                //    equityHolder.EquityHolderCompanyInfo.Status == EquityHolderStatus.Terminated) break;

                if (existingEntity == null)
                {
                    existingEntity = new EMS_EQUITYHOLDER_DATA();
                    existingEntity.ASOFDATE = asOfDate.Date;
                    existingEntity.EQUITYHOLDERID = equityHolder.Id;

                    existingEntity.RELATIONSHIPTOCOMPANYCODE = priorEntity.RELATIONSHIPTOCOMPANYCODE;
                    existingEntity.STATUSCODE = priorEntity.STATUSCODE;
                    existingEntity.NAMEDEXECUTIVE = priorEntity.NAMEDEXECUTIVE;
                    existingEntity.INSIDER = priorEntity.INSIDER;
                    existingEntity.DIRECTOR = priorEntity.DIRECTOR;
                    existingEntity.OWNERSHIPPERCENT = priorEntity.OWNERSHIPPERCENT;
                    existingEntity.OFFICERFLAG = priorEntity.OFFICERFLAG;
                    existingEntity.ANNUALSALARY = priorEntity.ANNUALSALARY;
                    existingEntity.SECTION16INSIDER = priorEntity.SECTION16INSIDER;
                    existingEntity.TERMINATIONTYPELOOKUPID = priorEntity.TERMINATIONTYPELOOKUPID;
                    existingEntity.CITIZENSHIPCOUNTRYCODE = priorEntity.CITIZENSHIPCOUNTRYCODE;
                    existingEntity.COMPENSATIONSOURCECOUNTRYCODE = priorEntity.COMPENSATIONSOURCECOUNTRYCODE;
                    existingEntity.HOMECOUNTRYLOOKUPID = priorEntity.HOMECOUNTRYLOOKUPID;
                    existingEntity.HOSTCOUNTRYLOOKUPID = priorEntity.HOSTCOUNTRYLOOKUPID;
                    existingEntity.TAXGROUPLOOKUPID = priorEntity.TAXGROUPLOOKUPID;

                    existingEntity.LASTMODUSERID = userId;
                    existingEntity.LASTMODDATETIME = DateTime.Now;

                    existingEntity.EXPATRIATETAXSTATUSLOOKUPID = priorEntity.EXPATRIATETAXSTATUSLOOKUPID;
                    existingEntity.EXERCISETAXTREATMENTLOOKUPID = priorEntity.EXERCISETAXTREATMENTLOOKUPID;
                    existingEntity.FLAG10B51 = priorEntity.FLAG10B51;
                    context.EMS_EQUITYHOLDER_DATA.Add(existingEntity);
                }

                var comparisonDate = asOfDate.Date;
                var hasRollfwd = rollForward.STATUSCODE != null && rollForward.STATUSCODE != "X";
                if (equityHolder.EquityHolderCompanyInfo.StatusAsOf == comparisonDate || hasRollfwd)
                {
                    var settingValue = translator.TranslateEquityHolderStatus(equityHolder.EquityHolderCompanyInfo.Status);
                    if (hasRollfwd)
                    {
                        if (existingEntity.STATUSCODE != rollForward.STATUSCODE && existingEntity.STATUSCODE != null)
                            rollForward.STATUSCODE = "X";
                        else
                        {
                            existingEntity.STATUSCODE = settingValue;
                            if (equityHolder.EquityHolderCompanyInfo.Status != EquityHolderStatus.Terminated)
                            {
                                existingEntity.TERMINATIONTYPELOOKUPID = null;
                            }
                            else
                            {
                                existingEntity.TERMINATIONTYPELOOKUPID = equityHolder.EquityHolderCompanyInfo.TerminationTypeId;
                            }
                        }
                    }
                    else
                    {
                        if (existingEntity.STATUSCODE != settingValue && rollForward.STATUSCODE != "X")
                        {
                            rollForward.STATUSCODE = existingEntity.STATUSCODE;
                        }
                        existingEntity.STATUSCODE = settingValue;
                        if (equityHolder.EquityHolderCompanyInfo.Status != EquityHolderStatus.Terminated)
                        {
                            existingEntity.TERMINATIONTYPELOOKUPID = null;
                        }
                        else
                        {
                            existingEntity.TERMINATIONTYPELOOKUPID = equityHolder.EquityHolderCompanyInfo.TerminationTypeId;
                        }
                    }
                }

                hasRollfwd = rollForward.RELATIONSHIPTOCOMPANYCODE != null && rollForward.RELATIONSHIPTOCOMPANYCODE != "X";
                if (equityHolder.EquityHolderCompanyInfo.RelationshipAsOf.Date == comparisonDate || hasRollfwd)
                {
                    string settingValue = translator.TranslateEquityHolderRelationship(equityHolder.EquityHolderCompanyInfo.Relationship);
                    if (hasRollfwd)
                    {
                        if (existingEntity.RELATIONSHIPTOCOMPANYCODE != rollForward.RELATIONSHIPTOCOMPANYCODE && existingEntity.RELATIONSHIPTOCOMPANYCODE != null)
                            rollForward.RELATIONSHIPTOCOMPANYCODE = "X";
                        else
                            existingEntity.RELATIONSHIPTOCOMPANYCODE = settingValue;
                    }
                    else
                    {
                        if (existingEntity.RELATIONSHIPTOCOMPANYCODE != settingValue && rollForward.RELATIONSHIPTOCOMPANYCODE != "X")
                            rollForward.RELATIONSHIPTOCOMPANYCODE = existingEntity.RELATIONSHIPTOCOMPANYCODE;

                        existingEntity.RELATIONSHIPTOCOMPANYCODE = settingValue;
                    }
                }

                hasRollfwd = rollForward.NAMEDEXECUTIVE != null && rollForward.NAMEDEXECUTIVE != "X";
                if (equityHolder.EquityHolderCompanyInfo.IsNamedExecutiveAsOf.Date == comparisonDate || hasRollfwd)
                {
                    UpdateBoolColumnForEquityholder(equityHolder.EquityHolderCompanyInfo.IsNamedExecutive, hasRollfwd, ref existingEntity, ref rollForward, "NAMEDEXECUTIVE", userId);
                }

                hasRollfwd = rollForward.INSIDER != null && rollForward.INSIDER != "X";
                if (equityHolder.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf.Date == comparisonDate || hasRollfwd)
                {
                    UpdateBoolColumnForEquityholder(equityHolder.EquityHolderCompanyInfo.IsBlackoutInsider, hasRollfwd, ref existingEntity, ref rollForward, "INSIDER", userId);
                }

                hasRollfwd = rollForward.DIRECTOR != null && rollForward.DIRECTOR != "X";
                if (equityHolder.EquityHolderCompanyInfo.IsDirectorAsOf.Date == comparisonDate || hasRollfwd)
                {
                    UpdateBoolColumnForEquityholder(equityHolder.EquityHolderCompanyInfo.IsDirector, hasRollfwd, ref existingEntity, ref rollForward, "DIRECTOR", userId);
                }

                hasRollfwd = rollForward.OWNERSHIPPERCENT != null && rollForward.OWNERSHIPPERCENT != -1;
                if (equityHolder.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf.Date == comparisonDate || hasRollfwd)
                {
                    // cannot use generic, as it is not prepared to handle non-bool
                    //UpdateBoolColumnForEquityholder(equityHolder.EquityHolderCompanyInfo.OwnershipPercent == 10.5m, hasRollfwd, existingEntity, ref rollForward, "OWNERSHIPPERCENT");
                    if (hasRollfwd)
                    {
                        if (existingEntity.OWNERSHIPPERCENT == rollForward.OWNERSHIPPERCENT)
                            rollForward.OWNERSHIPPERCENT = -1;
                        else
                            existingEntity.OWNERSHIPPERCENT = rollForward.OWNERSHIPPERCENT;
                    }
                    else
                    {
                        var currVal = equityHolder.EquityHolderCompanyInfo.OwnershipPercent;
                        if (existingEntity.OWNERSHIPPERCENT != currVal && rollForward.OWNERSHIPPERCENT != -1)
                            rollForward.OWNERSHIPPERCENT = currVal;

                        existingEntity.OWNERSHIPPERCENT = currVal;
                    }
                }

                hasRollfwd = rollForward.OFFICERFLAG != null && rollForward.OFFICERFLAG != "X";
                if (equityHolder.EquityHolderCompanyInfo.IsOfficerAsOf.Date == comparisonDate || hasRollfwd)
                {
                    UpdateBoolColumnForEquityholder(equityHolder.EquityHolderCompanyInfo.IsOfficer, hasRollfwd, ref existingEntity, ref rollForward, "OFFICERFLAG", userId);
                }

                hasRollfwd = rollForward.SECTION16INSIDER != null && rollForward.SECTION16INSIDER != "X";
                if (equityHolder.EquityHolderCompanyInfo.IsSection16InsiderAsOf.Date == comparisonDate || hasRollfwd)
                {
                    UpdateBoolColumnForEquityholder(equityHolder.EquityHolderCompanyInfo.IsSection16Insider, hasRollfwd, ref existingEntity, ref rollForward, "SECTION16INSIDER", userId);
                }

                hasRollfwd = rollForward.EXERCISETAXTREATMENTLOOKUPID != null && rollForward.EXERCISETAXTREATMENTLOOKUPID != -1;
                if (equityHolder.EquityHolderInfo.ExerciseTaxTreatmentAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.ExerciseTaxTreatment, LookupCategory.ExerciseTaxTreatment, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "EXERCISETAXTREATMENTLOOKUPID", userId);
                }

                hasRollfwd = rollForward.CITIZENSHIPCOUNTRYCODE != null && rollForward.CITIZENSHIPCOUNTRYCODE != -1;
                if (equityHolder.EquityHolderInfo.CitizenshipAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.Citizenship, LookupCategory.Country, false, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "CITIZENSHIPCOUNTRYCODE", userId);
                }

                hasRollfwd = rollForward.COMPENSATIONSOURCECOUNTRYCODE != null && rollForward.COMPENSATIONSOURCECOUNTRYCODE != -1;
                if (equityHolder.EquityHolderInfo.CompensationSourceAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.CompensationSource, LookupCategory.Country, false, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "COMPENSATIONSOURCECOUNTRYCODE", userId);
                }

                hasRollfwd = rollForward.EXPATRIATETAXSTATUSLOOKUPID != null && rollForward.EXPATRIATETAXSTATUSLOOKUPID != -1;
                if (equityHolder.EquityHolderInfo.ExpatriateTaxStatusAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.ExpatriateTaxStatus, LookupCategory.ExpatriateTaxStatus, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "EXPATRIATETAXSTATUSLOOKUPID", userId);
                }

                hasRollfwd = rollForward.HOMECOUNTRYLOOKUPID != null && rollForward.HOMECOUNTRYLOOKUPID != -1;
                if (equityHolder.EquityHolderInfo.HomeCountryAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.HomeCountry, LookupCategory.Country, false, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "HOMECOUNTRYLOOKUPID", userId);
                }

                hasRollfwd = rollForward.HOSTCOUNTRYLOOKUPID != null && rollForward.HOSTCOUNTRYLOOKUPID != -1;
                if (equityHolder.EquityHolderInfo.HostCountryAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.HostCountry, LookupCategory.Country, false, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "HOSTCOUNTRYLOOKUPID", userId);
                }

                hasRollfwd = rollForward.TAXGROUPLOOKUPID != null && rollForward.TAXGROUPLOOKUPID != -1;
                if (equityHolder.EquityHolderInfo.TaxGroupAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = ReverseGeneralLookup(equityHolder.EquityHolderInfo.TaxGroup, LookupCategory.TaxGroup, true, companyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                    UpdateLookupColumnForEquityholder(settingValue, hasRollfwd, ref existingEntity, ref rollForward, "TAXGROUPLOOKUPID", userId);
                }

                hasRollfwd = rollForward.ANNUALSALARY != -2 && rollForward.ANNUALSALARY != -1;
                if (equityHolder.EquityHolderInfo.AnnualSalaryAsOf.Date == comparisonDate || hasRollfwd)
                {
                    decimal? settingValue = equityHolder.EquityHolderInfo.AnnualSalary;

                    var property = existingEntity.GetType().GetProperty("ANNUALSALARY");
                    var existingValue = (decimal?)property.GetValue(existingEntity, null);
                    var rollFwdValue = (decimal?)property.GetValue(rollForward, null);
                    if (hasRollfwd)
                    {
                        if (existingValue == rollFwdValue)
                            property.SetValue(existingEntity, rollFwdValue);
                        else
                            property.SetValue(rollForward, -1m);
                    }
                    else
                    {
                        if (existingValue != settingValue)
                            property.SetValue(rollForward, existingValue);

                        property.SetValue(existingEntity, settingValue);
                    }
                }

                hasRollfwd = rollForward.FLAG10B51 != null && rollForward.FLAG10B51 != "X";
                if (equityHolder.EquityHolderInfo.Is10b51AsOf.Date == comparisonDate || hasRollfwd)
                {
                    UpdateBoolColumnForEquityholder(equityHolder.EquityHolderInfo.Is10b51, hasRollfwd, ref existingEntity, ref rollForward, nameof(EMS_EQUITYHOLDER_DATA.FLAG10B51), userId);
                }

                //existingEntity.ANNUALSALARY = equityHolder.EquityHolderInfo.AnnualSalaryAsOf.Date == comparisonDate ? equityHolder.EquityHolderInfo.AnnualSalary : priorEntity.ANNUALSALARY;
                //existingEntity.SECTION16INSIDER = equityHolder.EquityHolderCompanyInfo.IsSection16InsiderAsOf.Date == comparisonDate ? equityHolder.EquityHolderCompanyInfo.IsSection16Insider ? "Y" : "N" : priorEntity.SECTION16INSIDER;
                //if (string.IsNullOrEmpty(existingEntity.SECTION16INSIDER)) existingEntity.SECTION16INSIDER = "N";

                existingEntity.TAXSTATUSLOOKUPID = null; // appears to be deprecated in the old system. See equityholder_detail.aspx.vb line 367
                existingEntity.TAXJURISDICTIONID = null; // appears to be deprecated in the old system. See equityholder_detail.aspx.vb line 367
                existingEntity.FLAG_PARTSRECORD = "N"; // this means it came from the UI and not the importer

                priorEntity = existingEntity;
                context.SaveChanges();
            }

            // do the hire date dance, if needed, after all the dates have been processed
            CleanDuplicateAsOfDateRecords(equityHolder.Id, equityHolder.EquityHolderCompanyInfo.StatusAsOf.Date, updateHireDate);
        }

        [Trace]
        private void UpdateLookupColumnForEquityholder(decimal? settingValue, bool hasRollfwd, ref EMS_EQUITYHOLDER_DATA existingEntity, ref EMS_EQUITYHOLDER_DATA rollForward, string inProp, int userId)
        {
            var property = existingEntity.GetType().GetProperty(inProp);
            var existingValue = (decimal?)property.GetValue(existingEntity, null);
            var rollFwdValue = (decimal?)property.GetValue(rollForward, null);
            if (hasRollfwd)
            {
                if (existingValue == rollFwdValue || existingValue == null)
                    property.SetValue(existingEntity, settingValue);
                else
                    property.SetValue(rollForward, -1m);
            }
            else
            {
                if (existingValue != settingValue)
                {
                    property.SetValue(rollForward, existingValue);

                    //update the historical user/timestamp only if we've actually changed a value
                    if (settingValue != 0 && settingValue != null)
                    {
                        existingEntity.LASTMODDATETIME = DateTime.Now;
                        existingEntity.LASTMODUSERID = userId;
                    }
                }

                property.SetValue(existingEntity, settingValue == 0 ? null : settingValue);
            }
        }

        [Trace]
        private EMS_EQUITYHOLDER_DATA UpdateBoolColumnForEquityholder(bool settingValue, bool hasRollfwd, ref EMS_EQUITYHOLDER_DATA existingEntity, ref EMS_EQUITYHOLDER_DATA rollForward, string inProp, int userId, bool asDecimal = false)
        {
            var property = existingEntity.GetType().GetProperty(inProp);
            var existingValue = property.GetValue(existingEntity, null) as string;
            var rollFwdValue = property.GetValue(rollForward, null) as string;
            if (hasRollfwd)
            {
                if (existingValue == rollFwdValue)
                    property.SetValue(rollForward, "X");
                else
                    property.SetValue(existingEntity, rollFwdValue);
            }
            else
            {
                var currVal = settingValue ? "Y" : "N";
                if (existingValue != currVal && rollFwdValue != "X")
                {
                    property.SetValue(rollForward, currVal);
                    existingEntity.LASTMODDATETIME = DateTime.Now;
                    existingEntity.LASTMODUSERID = userId;
                }

                property.SetValue(existingEntity, currVal);
            }
            return existingEntity;
        }

        [Trace]
        private void CleanDuplicateAsOfDateRecords(int equityHolderId, DateTime hireDate = new DateTime(), bool protectHireDate = false)
        {
            var hireCompareDate = hireDate.Date;
            var entities = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId).OrderBy(x => x.ASOFDATE).ToList();
            EMS_EQUITYHOLDER_DATA priorEntity = null;
            for (int i = 0; i < entities.Count(); i++)
            {
                if (priorEntity == null)
                {
                    priorEntity = entities[i];
                    continue;
                }

                // kill dupe
                var currentEntity = entities[i];
                if (currentEntity.RELATIONSHIPTOCOMPANYCODE == priorEntity.RELATIONSHIPTOCOMPANYCODE
                    && currentEntity.STATUSCODE == priorEntity.STATUSCODE
                    && currentEntity.NAMEDEXECUTIVE == priorEntity.NAMEDEXECUTIVE
                    && currentEntity.INSIDER == priorEntity.INSIDER
                    && currentEntity.DIRECTOR == priorEntity.DIRECTOR
                    && currentEntity.OWNERSHIPPERCENT == priorEntity.OWNERSHIPPERCENT
                    && currentEntity.OFFICERFLAG == priorEntity.OFFICERFLAG
                    && currentEntity.TERMINATIONTYPELOOKUPID == priorEntity.TERMINATIONTYPELOOKUPID
                    && currentEntity.EXERCISETAXTREATMENTLOOKUPID == priorEntity.EXERCISETAXTREATMENTLOOKUPID
                    && currentEntity.TAXJURISDICTIONID == priorEntity.TAXJURISDICTIONID
                    && currentEntity.TAXSTATUSLOOKUPID == priorEntity.TAXSTATUSLOOKUPID
                    && currentEntity.TAXGROUPLOOKUPID == priorEntity.TAXGROUPLOOKUPID
                    && currentEntity.CITIZENSHIPCOUNTRYCODE == priorEntity.CITIZENSHIPCOUNTRYCODE
                    && currentEntity.COMPENSATIONSOURCECOUNTRYCODE == priorEntity.COMPENSATIONSOURCECOUNTRYCODE
                    && currentEntity.EXPATRIATETAXSTATUSLOOKUPID == priorEntity.EXPATRIATETAXSTATUSLOOKUPID
                    && currentEntity.HOMECOUNTRYLOOKUPID == priorEntity.HOMECOUNTRYLOOKUPID
                    && currentEntity.HOSTCOUNTRYLOOKUPID == priorEntity.HOSTCOUNTRYLOOKUPID
                    && currentEntity.ANNUALSALARY == priorEntity.ANNUALSALARY
                    && currentEntity.SECTION16INSIDER == priorEntity.SECTION16INSIDER
                    && currentEntity.FLAG10B51 == priorEntity.FLAG10B51)
                {
                    if (currentEntity.ASOFDATE == hireCompareDate && protectHireDate)
                    {
                        context.EMS_EQUITYHOLDER_DATA.Remove(priorEntity);
                    }
                    else
                    {
                        context.EMS_EQUITYHOLDER_DATA.Remove(currentEntity);
                    }

                    continue;
                }

                // kill empty record
                if (currentEntity.RELATIONSHIPTOCOMPANYCODE == null
                    && currentEntity.NAMEDEXECUTIVE == null
                    && currentEntity.INSIDER == null
                    && currentEntity.DIRECTOR == null
                    && ((currentEntity.OWNERSHIPPERCENT == 0 && priorEntity.OWNERSHIPPERCENT == 0) || currentEntity.OWNERSHIPPERCENT == null)
                    && currentEntity.OFFICERFLAG == null
                    && currentEntity.TERMINATIONTYPELOOKUPID == null
                    && currentEntity.EXERCISETAXTREATMENTLOOKUPID == null
                    && currentEntity.TAXJURISDICTIONID == null
                    && currentEntity.TAXSTATUSLOOKUPID == null
                    && currentEntity.TAXGROUPLOOKUPID == null
                    && currentEntity.CITIZENSHIPCOUNTRYCODE == null
                    && currentEntity.COMPENSATIONSOURCECOUNTRYCODE == null
                    && currentEntity.EXPATRIATETAXSTATUSLOOKUPID == null
                    && currentEntity.HOMECOUNTRYLOOKUPID == null
                    && currentEntity.HOSTCOUNTRYLOOKUPID == null
                    && currentEntity.ANNUALSALARY == 0 && priorEntity.ANNUALSALARY == 0
                    && currentEntity.SECTION16INSIDER == "N" && priorEntity.SECTION16INSIDER == "N"
                    && currentEntity.STATUSCODE == priorEntity.STATUSCODE
                    && currentEntity.FLAG10B51 == "N" && priorEntity.FLAG10B51 == "N")
                {
                    if (currentEntity.ASOFDATE == hireCompareDate && protectHireDate)
                    {
                        // pull forward
                        if (currentEntity.RELATIONSHIPTOCOMPANYCODE == null) currentEntity.RELATIONSHIPTOCOMPANYCODE = priorEntity.RELATIONSHIPTOCOMPANYCODE;
                        if (currentEntity.NAMEDEXECUTIVE == null) currentEntity.NAMEDEXECUTIVE = priorEntity.NAMEDEXECUTIVE;
                        if (currentEntity.INSIDER == null) currentEntity.INSIDER = priorEntity.INSIDER;
                        if (currentEntity.DIRECTOR == null) currentEntity.DIRECTOR = priorEntity.DIRECTOR;
                        if (currentEntity.OWNERSHIPPERCENT == 0 || currentEntity.OWNERSHIPPERCENT == null) currentEntity.OWNERSHIPPERCENT = priorEntity.OWNERSHIPPERCENT;
                        if (currentEntity.OFFICERFLAG == null) currentEntity.OFFICERFLAG = priorEntity.OFFICERFLAG;
                        if (currentEntity.TERMINATIONTYPELOOKUPID == null) currentEntity.TERMINATIONTYPELOOKUPID = priorEntity.TERMINATIONTYPELOOKUPID;
                        if (currentEntity.EXERCISETAXTREATMENTLOOKUPID == null) currentEntity.EXERCISETAXTREATMENTLOOKUPID = priorEntity.EXERCISETAXTREATMENTLOOKUPID;
                        if (currentEntity.TAXJURISDICTIONID == null) currentEntity.TAXJURISDICTIONID = priorEntity.TAXJURISDICTIONID;
                        if (currentEntity.TAXSTATUSLOOKUPID == null) currentEntity.TAXSTATUSLOOKUPID = priorEntity.TAXSTATUSLOOKUPID;
                        if (currentEntity.TAXGROUPLOOKUPID == null) currentEntity.TAXGROUPLOOKUPID = priorEntity.TAXGROUPLOOKUPID;
                        if (currentEntity.CITIZENSHIPCOUNTRYCODE == null) currentEntity.CITIZENSHIPCOUNTRYCODE = priorEntity.CITIZENSHIPCOUNTRYCODE;
                        if (currentEntity.COMPENSATIONSOURCECOUNTRYCODE == null) currentEntity.COMPENSATIONSOURCECOUNTRYCODE = priorEntity.COMPENSATIONSOURCECOUNTRYCODE;
                        if (currentEntity.EXPATRIATETAXSTATUSLOOKUPID == null) currentEntity.EXPATRIATETAXSTATUSLOOKUPID = priorEntity.EXPATRIATETAXSTATUSLOOKUPID;
                        if (currentEntity.HOMECOUNTRYLOOKUPID == null) currentEntity.HOMECOUNTRYLOOKUPID = priorEntity.HOMECOUNTRYLOOKUPID;
                        if (currentEntity.HOSTCOUNTRYLOOKUPID == null) currentEntity.HOSTCOUNTRYLOOKUPID = priorEntity.HOSTCOUNTRYLOOKUPID;
                        if (currentEntity.ANNUALSALARY == 0) currentEntity.ANNUALSALARY = priorEntity.ANNUALSALARY;
                        if (currentEntity.SECTION16INSIDER == "N") currentEntity.SECTION16INSIDER = priorEntity.SECTION16INSIDER;
                        if (currentEntity.FLAG10B51 == "N") currentEntity.FLAG10B51 = priorEntity.FLAG10B51;
                        continue;
                    }
                    context.EMS_EQUITYHOLDER_DATA.Remove(currentEntity);
                }

                priorEntity = currentEntity;
            }

            context.SaveChanges();

            // now that's all said and done, make sure the "new hire date" is the oldest record
            //if (protectHireDate)
            //{
            //    var killRecords = context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE < hireCompareDate);
            //    context.EMS_EQUITYHOLDER_DATA.RemoveRange(killRecords);
            //    context.SaveChanges();
            //}
        }

        [Trace]
        private void UpdateEquityHolderAddress(Address address, int equityHolderId, int companyId, int userId)
        {
            var invalidAsOf = new DateTime(0001, 01, 01);

            // if the date is invalid, bail
            if (address.AsOfDate == invalidAsOf)
            {
                return;
            }

            string addressCode = "";
            if (address.AddressType == AddressType.Residential) addressCode = "R";
            if (address.AddressType == AddressType.Work) addressCode = "W";
            var entity = context.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(x =>
                        x.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == address.AsOfDate.Date &&
                        x.LOCATIONTYPECODE == addressCode && x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            if (entity == null)
            {
                entity = CreateAddressEntity(address, equityHolderId, companyId);
                context.EMS_EQUITYHOLDER_LOCATIONS.Add(entity);
            }
            else
            {
                entity.ADDRESSLINE1 = address.AddressLine1;
                entity.ADDRESSLINE2 = address.AddressLine2;
                entity.ADDRESSLINE3 = address.AddressLine3;
                entity.ADDRESSLINE4 = address.AddressLine4;
                entity.CITY = address.City;
                entity.STATEORPROVINCECODE =
                    context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == address.State && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.State)
                        .Select(y => y.VALUE).FirstOrDefault();
                entity.POSTALCODE = address.PostalCode;
                entity.COUNTRYCODE =
                    context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == address.Country && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                        .Select(y => y.VALUE).FirstOrDefault();

                entity.DISTRICTORREGION = address.District;
                entity.FAXPHONE = address.Fax;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.OFFICEPHONE = address.Phone;
                entity.CELLPHONE = address.CellPhone;
            }
        }

        [Trace]
        private List<DateSensitivePrimitive> CondenseAsOfPrimitives(List<DateSensitivePrimitive> data)
        {
            var workingArray = data.OrderBy(x => x.AsOfDate).ToList();
            var newArray = new List<DateSensitivePrimitive>();

            for (int i = 0; i < workingArray.Count; i++)
            {
                if (workingArray[i].Identifier == null) workingArray[i].Identifier = "";
                if (workingArray[i].Value == null) workingArray[i].Value = "";

                if (i == 0)
                {
                    newArray.Add(workingArray[i]);
                    continue;
                }

                if (workingArray[i - 1].Identifier == workingArray[i].Identifier)
                {
                    continue;
                }

                newArray.Add(workingArray[i]);
            }

            while (true)
            {
                if (newArray.Count == 0) break;
                var lastItem = newArray.Last();
                if (lastItem.Identifier == "" && lastItem.Value == "")
                {
                    newArray.RemoveAt(newArray.Count - 1);
                }
                else
                {
                    break;
                }
            }


            return newArray;
        }

        [Trace]
        private void UpdateTaxEntity(int equityHolderId, DateTime asOfDate, int taxEntityID, int userId)
        {
            if (taxEntityID != 0)
            {
                // fire off the user proc to update/attach the associated login. 
                var userParams = new[]
                {
                    new OracleParameter("inequityholderid", OracleDbType.Decimal).Value = equityHolderId,
                    new OracleParameter("inasofdate", OracleDbType.Varchar2).Value = asOfDate.Date.ToShortDateString(),
                    new OracleParameter("intaxentityid", OracleDbType.Decimal).Value = taxEntityID,
                    new OracleParameter("inuserid", OracleDbType.Decimal).Value = userId
                };
                context.Database.ExecuteSqlCommand(
                    "BEGIN sp_ems_update_eqh_taxentity(inequityholderid => :inequityholderid,inasofdate => :inasofdate,intaxentityid => :intaxentityid,inuserid => :inuserid); END;",
                    userParams);

                var entity = context.EMS_EQUITYHOLDER_TAX_ENTITIES.FirstOrDefault(
                    x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate.Date);
                if (entity == null)
                {
                    entity = new EMS_EQUITYHOLDER_TAX_ENTITY();
                    entity.ASOFDATE = asOfDate.Date;
                    entity.EQUITYHOLDERID = equityHolderId;
                }
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.TAXENTITYID = taxEntityID;
                context.SaveChanges();
            }
            else
            {
                var entity = context.EMS_EQUITYHOLDER_TAX_ENTITIES.FirstOrDefault(
                    x => x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate.Date);
                if (entity != null)
                {
                    context.EMS_EQUITYHOLDER_TAX_ENTITIES.Remove(entity);
                    context.SaveChanges();
                }
            }

        }

        [Trace]
        public Address GetAddress(int equityHolderID, int companyId, DateTime asOfDate, AddressType addressType)
        {
            string addressCode = "";
            if (addressType == AddressType.Residential) addressCode = "R";
            if (addressType == AddressType.Work) addressCode = "W";

            var entity =
                context.EMS_EQUITYHOLDER_LOCATIONS.FirstOrDefault(x => x.EQUITYHOLDERID == equityHolderID && x.LOCATIONTYPECODE == addressCode &&
                        x.ASOFDATE ==
                        context.EMS_EQUITYHOLDER_LOCATIONS.Where(y => y.EQUITYHOLDERID == equityHolderID && y.LOCATIONTYPECODE == addressCode)
                            .Select(y => y.ASOFDATE)
                            .Max());

            if (entity == null) return new Address();

            var address = new Address();
            address.AsOfDate = asOfDate;
            address.AddressLine1 = entity.ADDRESSLINE1;
            address.AddressLine2 = entity.ADDRESSLINE2;
            address.AddressLine3 = entity.ADDRESSLINE3;
            address.AddressLine4 = entity.ADDRESSLINE4;
            address.City = entity.CITY;
            address.State = context.BS__LOOKUP_VALUES.Where(x => x.VALUE == entity.STATEORPROVINCECODE && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.State)
                        .Select(y => y.DESCRIPTION).FirstOrDefault();
            address.StateCode = entity.STATEORPROVINCECODE;
            address.District = entity.DISTRICTORREGION;
            address.PostalCode = entity.POSTALCODE;
            address.Country = context.BS__LOOKUP_VALUES.Where(x => x.VALUE == entity.COUNTRYCODE && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                        .Select(y => y.DESCRIPTION).FirstOrDefault();
            address.CountryCode = entity.COUNTRYCODE;
            address.Phone = entity.OFFICEPHONE;
            address.Fax = entity.FAXPHONE;
            address.CellPhone = entity.CELLPHONE;
            address.AddressType = addressType;

            return address;
        }

        [Trace]
        private List<Address> QueryAddresses(int equityHolderId, int companyId, AddressType addressType)
        {
            string addressCode = "";
            if (addressType == AddressType.Residential) addressCode = "R";
            if (addressType == AddressType.Work) addressCode = "W";

            var entities = context.EMS_EQUITYHOLDER_LOCATIONS.Where(
                x =>
                    x.EQUITYHOLDERID == equityHolderId && x.EMS_EQUITYHOLDER.COMPANYID == companyId &&
                    x.LOCATIONTYPECODE == addressCode);

            var addresses = new List<Address>();
            foreach (var entity in entities.ToList())
            {
                var address = new Address();
                address.AsOfDate = entity.ASOFDATE;
                address.AddressLine1 = entity.ADDRESSLINE1;
                address.AddressLine2 = entity.ADDRESSLINE2;
                address.AddressLine3 = entity.ADDRESSLINE3;
                address.AddressLine4 = entity.ADDRESSLINE4;
                address.City = entity.CITY;
                address.State = context.BS__LOOKUP_VALUES.Where(x => x.VALUE.Equals(entity.STATEORPROVINCECODE, StringComparison.OrdinalIgnoreCase) && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.State)
                        .Select(y => y.DESCRIPTION).FirstOrDefault();
                address.District = entity.DISTRICTORREGION;
                address.PostalCode = entity.POSTALCODE;
                address.Country = context.BS__LOOKUP_VALUES.Where(x => x.VALUE == entity.COUNTRYCODE && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                        .Select(y => y.DESCRIPTION).FirstOrDefault();
                address.Phone = entity.OFFICEPHONE;
                address.Fax = entity.FAXPHONE;
                address.CellPhone = entity.CELLPHONE;
                address.AddressType = addressType;
                addresses.Add(address);
            }

            return addresses;
        }

        [Trace]
        private EMS_EQUITYHOLDER_LOCATION CreateAddressEntity(Address model, int equityHolderId, int companyId)
        {
            if (model == null) return null;
            string addressCode = "";
            if (model.AddressType == AddressType.Residential) addressCode = "R";
            if (model.AddressType == AddressType.Work) addressCode = "W";

            var address = new EMS_EQUITYHOLDER_LOCATION();
            address.ASOFDATE = model.AsOfDate.Date;
            address.ADDRESSLINE1 = model.AddressLine1;
            address.ADDRESSLINE2 = model.AddressLine2;
            address.ADDRESSLINE3 = model.AddressLine3;
            address.ADDRESSLINE4 = model.AddressLine4;
            address.CITY = model.City;
            address.STATEORPROVINCECODE =
                context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == model.State && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.State)
                    .Select(y => y.VALUE).FirstOrDefault();
            address.COUNTRYCODE =
                context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == model.Country && x.COMPANYID == companyId && x.LOOKUPCATEGORYID == (int)LookupCategory.Country)
                    .Select(y => y.VALUE).FirstOrDefault();
            address.DISTRICTORREGION = model.District;
            address.POSTALCODE = model.PostalCode;
            address.EQUITYHOLDERID = equityHolderId;
            address.OFFICEPHONE = model.Phone;
            address.FAXPHONE = model.Fax;
            address.CELLPHONE = model.CellPhone;
            address.LOCATIONTYPECODE = addressCode;

            return address;
        }

        [Trace]
        private EMS_EQUITYHOLDER_LOOKUP_CATEG GetEquityHolderLookup(int equityHolderId, LookupCategory category, DateTime asOfDate)
        {
            int categoryId = (int)category;
            var entity =
                context.EMS_EQUITYHOLDER_LOOKUP_CATEG.FirstOrDefault(
                    x =>
                        x.EQUITYHOLDERID == equityHolderId && x.ASOFDATE == asOfDate && x.LOOKUPCATEGORYID == categoryId);
            return entity; // this could be null, and that's OK
        }

        [Trace]
        private EMS_EQUITYHOLDER_LOOKUP_CATEG CreateEquityholderLookupCategory(int equityholderId, int userId, DateTime asOfDate, string valueAssignment, LookupCategory lookupCategory, int companyId, bool useValueInsteadOfDesc)
        {
            int lookupDec = (int)lookupCategory;
            var newEntry = new EMS_EQUITYHOLDER_LOOKUP_CATEG();
            newEntry.ASOFDATE = asOfDate;
            newEntry.EQUITYHOLDERID = equityholderId;
            newEntry.FLAG_PARTSRECORD = "N";
            newEntry.LASTMODDATETIME = DateTime.Now;
            newEntry.LASTMODUSERID = userId;
            newEntry.LOOKUPCATEGORYID = lookupDec;
            var lookupObject = ReverseGeneralLookup(valueAssignment, lookupCategory, useValueInsteadOfDesc, companyId).FirstOrDefault();
            if (lookupObject == null) return null;
            lookupObject.VALUE = valueAssignment;
            newEntry.BS__LOOKUP_VALUE = lookupObject;
            return newEntry;
        }

        [Trace]
        private void UpdateUserLogin(string userTypeCode, int companyKey, int userKey, int roleID, int currentUserID)
        {
            // fire off the user proc to update/attach the associated login. 
            var userParams = new[]
            {
                new OracleParameter("inusertypecode",OracleDbType.Varchar2).Value = userTypeCode,
                new OracleParameter("incompanykey",OracleDbType.Decimal).Value = companyKey,
                new OracleParameter("inuserkey",OracleDbType.Decimal).Value = userKey,
                // the Null below means a new user is created. This is only called from the Create method, so we are fine. Be aware of this behavior!
                new OracleParameter("inuserid",OracleDbType.Decimal).Value = DBNull.Value,
                new OracleParameter("inroleid",OracleDbType.Decimal).Value = roleID,
                new OracleParameter("inlastmoduserid",OracleDbType.Decimal).Value = currentUserID,
                new OracleParameter("insupportcase",OracleDbType.Varchar2).Value = "N/A"
            };
            context.Database.ExecuteSqlCommand("BEGIN SP_EMS_CREATE_OR_ATTACH_USER(inusertypecode => :inusertypecode,incompanykey => :incompanykey,inuserkey => :inuserkey,inuserid => :inuserid,inroleid => :inroleid,inlastmoduserid => :inlastmoduserid,insupportcase => :insupportcase); END;", userParams);
        }

        [Trace]
        private void EquityholderCleanup(int equityHolderId)
        {
            context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_EQH_CLEANUP_NEW(:EQH);END;", equityHolderId);
            //context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_EQH_CLEANUP(:EQH);END;", equityHolderId);
        }

        [Trace]
        private void EquityholderRemoveNulls(int equityHolderId)
        {
            context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_DELETE_NULLS(:EQH);END;", equityHolderId);
        }

        [Trace]
        private void EquityholderDuplicateRemoval(int equityHolderId)
        {
            // disabled because we are handling multiple data records ourselves
            //context.Database.ExecuteSqlCommand("BEGIN PKG_EMS_EQUITYHOLDER.SP_EMS_DELETE_LASTDUPENTERED(:EQH);END;", equityHolderId);
        }

        [Trace]
        private IQueryable<BS__LOOKUP_VALUE> ReverseGeneralLookup(string lookupValueDesc, LookupCategory lookupCategory, bool useValue, int companyId = 0)
        {
            int lookupDec = (int)lookupCategory;
            if (LookupCompanyRequired(lookupCategory))
            {
                if (useValue)
                {
                    return context.BS__LOOKUP_VALUES.Where(x => x.VALUE == lookupValueDesc && x.LOOKUPCATEGORYID == lookupDec && x.COMPANYID == companyId);
                }
                return context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == lookupValueDesc && x.LOOKUPCATEGORYID == lookupDec && x.COMPANYID == companyId);

            }
            if (useValue)
            {
                return context.BS__LOOKUP_VALUES.Where(x => x.VALUE == lookupValueDesc && x.LOOKUPCATEGORYID == lookupDec);
            }
            return context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == lookupValueDesc && x.LOOKUPCATEGORYID == lookupDec);
        }

        [Trace]
        private bool LookupCompanyRequired(LookupCategory lookupCategory)
        {
            int lookupDec = (int)lookupCategory;
            bool companyRequired =
                context.BS__LOOKUP_CATEGORIES.Where(x => x.LOOKUPCATEGORYID == lookupDec)
                    .Select(x => x.COMPANYSPECIFICFLAG)
                    .FirstOrDefault() == "Y";
            return companyRequired;
        }

        [Trace]
        private EquityHolder ApplyBulkUpdate(EquityHolder eqh, Dictionary<BulkUpdateField, string> map, DateTime asOfDate)
        {
            var translator = new EquityHolderEnumTranslator();
            var workingEqh = eqh;
            var workingAsOfDate = asOfDate.Date;
            foreach (var kvp in map)
            {
                switch (kvp.Key)
                {
                    case BulkUpdateField.AnnualSalary:
                        workingEqh.EquityHolderInfo.AnnualSalary = kvp.Value.ToDecimal();
                        workingEqh.EquityHolderInfo.AnnualSalaryAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Branch:
                        workingEqh.EquityHolderCompanyInfo.Branch = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.BranchAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Citizenship:
                        workingEqh.EquityHolderInfo.Citizenship = kvp.Value;
                        workingEqh.EquityHolderInfo.CitizenshipAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.CompensationSource:
                        workingEqh.EquityHolderInfo.CompensationSource = kvp.Value;
                        workingEqh.EquityHolderInfo.CompensationSourceAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Department:
                        workingEqh.EquityHolderCompanyInfo.Department = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.DepartmentAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.ExerciseTaxTreatment:
                        workingEqh.EquityHolderInfo.ExerciseTaxTreatment = kvp.Value;
                        workingEqh.EquityHolderInfo.ExerciseTaxTreatmentAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.ExpatriateTaxStatus:
                        workingEqh.EquityHolderInfo.ExpatriateTaxStatus = kvp.Value;
                        workingEqh.EquityHolderInfo.ExpatriateTaxStatusAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.ExperienceGroup:
                        workingEqh.EquityHolderCompanyInfo.ExperienceGroup = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.ExperienceGroupAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.HireDate:
                        workingEqh.EquityHolderCompanyInfo.HireDate = kvp.Value.ToDateTime();
                        workingEqh.EquityHolderCompanyInfo.HireDateAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.HomeCountry:
                        workingEqh.EquityHolderInfo.HomeCountry = kvp.Value;
                        workingEqh.EquityHolderInfo.HomeCountryAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.HostCountry:
                        workingEqh.EquityHolderInfo.HostCountry = kvp.Value;
                        workingEqh.EquityHolderInfo.HostCountryAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Relationship:
                        workingEqh.EquityHolderCompanyInfo.Relationship = translator.TranslateEquityHolderRelationship(kvp.Value);
                        workingEqh.EquityHolderCompanyInfo.RelationshipAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Section:
                        workingEqh.EquityHolderCompanyInfo.Section = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.SectionAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Status:
                        workingEqh.EquityHolderCompanyInfo.Status = translator.TranslateEquityHolderStatus(kvp.Value);
                        workingEqh.EquityHolderCompanyInfo.StatusAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Subsidiary:
                        workingEqh.EquityHolderCompanyInfo.Subsidiary = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.SubsidiaryAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.SuspendAwardVestUponTerm:
                        workingEqh.EquityHolderCompanyInfo.SuspendAwardVestUponTerm = kvp.Value.ToBool();
                        break;
                    case BulkUpdateField.TaxEntityID:
                        workingEqh.EquityHolderCompanyInfo.TaxEntityID = kvp.Value.ToInt();
                        break;
                    case BulkUpdateField.TerminationDate:
                        workingEqh.EquityHolderCompanyInfo.TerminationDate = kvp.Value.ToDateTime();
                        workingEqh.EquityHolderCompanyInfo.TerminationDateAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.TerminationType:
                        workingEqh.EquityHolderCompanyInfo.TerminationType = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.TerminationTypeAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.Title:
                        workingEqh.EquityHolderCompanyInfo.Title = kvp.Value;
                        workingEqh.EquityHolderCompanyInfo.TitleAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.IsBlackoutInsider:
                        workingEqh.EquityHolderCompanyInfo.IsBlackoutInsider = kvp.Value.ToBool();
                        workingEqh.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.IsDirector:
                        workingEqh.EquityHolderCompanyInfo.IsDirector = kvp.Value.ToBool();
                        workingEqh.EquityHolderCompanyInfo.IsDirectorAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.IsNamedExecutive:
                        workingEqh.EquityHolderCompanyInfo.IsNamedExecutive = kvp.Value.ToBool();
                        workingEqh.EquityHolderCompanyInfo.IsNamedExecutiveAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.IsOfficer:
                        workingEqh.EquityHolderCompanyInfo.IsOfficer = kvp.Value.ToBool();
                        workingEqh.EquityHolderCompanyInfo.IsOfficerAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.IsOver10PercentOwner:
                        if (kvp.Value.ToBool())
                        {
                            workingEqh.EquityHolderCompanyInfo.OwnershipPercent = 10.5M;
                        }
                        else
                        {
                            workingEqh.EquityHolderCompanyInfo.OwnershipPercent = 0;
                        }

                        workingEqh.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.IsSection16Insider:
                        workingEqh.EquityHolderCompanyInfo.IsSection16Insider = kvp.Value.ToBool();
                        workingEqh.EquityHolderCompanyInfo.IsSection16InsiderAsOf = workingAsOfDate;
                        break;
                    case BulkUpdateField.ProhibitEsppLongShares:
                        workingEqh.ProhibitEsppLongShares = kvp.Value.ToBool();
                        break;
                    case BulkUpdateField.ProhibitOptionLongShares:
                        workingEqh.ProhibitOptionLongShares = kvp.Value.ToBool();
                        break;
                    case BulkUpdateField.ProhibitRsLongShares:
                        workingEqh.ProhibitRsLongShares = kvp.Value.ToBool();
                        break;
                }

            }
            return workingEqh;
        }

        [Trace]
        private string BuildFilterPredicateAsString(Dictionary<string, List<String>> filters, DateTime asOfDate, int companyId)
        {
            var comparisonDate = asOfDate.Date;
            var predicate = new StringBuilder();

            if (filters.ContainsKey("status"))
            {
                List<string> acceptableItems = filters["status"].ToList();
                if (acceptableItems.Count == 1)
                {
                    var acceptableStatus = acceptableItems.First();
                    predicate.Append("");
                    //predicate.And(x => OracleFunctions.F_WRAP_EQH_STATUS(x.EQUITYHOLDERID, comparisonDate) == acceptableStatus));
                }
                else
                {
                    //predicate = predicate.And(x => acceptableItems.Contains(OracleFunctions.F_WRAP_EQH_STATUS(x.EQUITYHOLDERID, comparisonDate)));
                }
            }
            if (filters.ContainsKey("searchEquityholder"))
            {
                var searchItem = filters["searchEquityholder"].FirstOrDefault().ToLower();
                predicate.Append("AND ( LOWER(EQUITYHOLDERCODE) LIKE '%' || :searchItem || '%' " +
                                  "OR  LOWER(FIRSTNAME) LIKE '%' || :searchItem || '%'" +
                                  "OR  LOWER(MIDDLENAME) LIKE '%' || :searchItem || '%'" +
                                  "OR  LOWER(LASTNAME) LIKE '%' || :searchItem || '%'" +
                                  " )");
                //predicate.And(
                //    x =>
                //        x.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()) || x.FIRSTNAME.ToLower().Contains(searchItem.ToLower()) ||
                //        x.MIDDLENAME.ToLower().Contains(searchItem.ToLower()) || x.LASTNAME.ToLower().Contains(searchItem.ToLower()));
            }

            if (filters.ContainsKey("searchBy") && filters.ContainsKey("searchText"))
            {
                var searchBy = filters["searchBy"].FirstOrDefault();
                var searchText = filters["searchText"].FirstOrDefault();
                if (searchBy.Equals("equityHolderCode"))
                {
                    predicate.Append("AND EQUITYHOLDER LIKE '%' || :searchText || '%'");
                }
                else if (searchBy.Equals("name"))
                {
                    predicate.Append("AND (FIRSTNAME LIKE '%' || :searchText || '%' OR LASTNAME LIKE '%' || :searchText || '%')");
                }
                else if (searchBy.Equals("taxid"))
                {
                    // function decrypt from F_DECRYPT
                    //predicate = predicate.And(x => OracleFunctions.F_DECRYPT(x.TAXID).Contains(searchText));
                }
            }
            if (filters.ContainsKey("dob"))
            {
                var str = filters["dob"].FirstOrDefault();
                var dateObj = JsonConvert.DeserializeObject<DateSearch>(str);
                //if (dateObj.OnDate.HasValue)
                //    predicate = predicate.And(x => x.DATEOFBIRTH == dateObj.OnDate.Value.Date);
                //if (dateObj.BeforeDate.HasValue)
                //    predicate = predicate.And(x => x.DATEOFBIRTH > dateObj.BeforeDate.Value.Date);
                //if (dateObj.AfterDate.HasValue)
                //    predicate = predicate.And(x => x.DATEOFBIRTH < dateObj.AfterDate.Value.Date);
                //if (dateObj.BetweenStart.HasValue && dateObj.BetweenEnd.HasValue)
                //    predicate = predicate.And(x => x.DATEOFBIRTH > dateObj.BetweenStart.Value.Date && x.DATEOFBIRTH < dateObj.BetweenEnd.Value.Date);
            }

            if (filters.ContainsKey("hireDate"))
            {
                var str = filters["hireDate"].FirstOrDefault();
                var dateObj = JsonConvert.DeserializeObject<DateSearch>(str);
                //if (dateObj.OnDate.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) == dateObj.OnDate.Value.Date);
                //if (dateObj.BeforeDate.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BeforeDate.Value.Date);
                //if (dateObj.AfterDate.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.AfterDate.Value.Date);
                //if (dateObj.BetweenStart.HasValue && dateObj.BetweenEnd.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BetweenStart.Value.Date && OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.BetweenEnd.Value.Date);
            }

            if (filters.ContainsKey("terminationDate"))
            {
                var str = filters["terminationDate"].FirstOrDefault();
                var dateObj = JsonConvert.DeserializeObject<DateSearch>(str);
                //if (dateObj.OnDate.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) == dateObj.OnDate.Value.Date);
                //if (dateObj.BeforeDate.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BeforeDate.Value.Date);
                //if (dateObj.AfterDate.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.AfterDate.Value.Date);
                //if (dateObj.BetweenStart.HasValue && dateObj.BetweenEnd.HasValue)
                //    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BetweenStart.Value.Date && OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.BetweenEnd.Value.Date);
            }

            if (filters.ContainsKey("relationships"))
            {
                var searchItem = filters["relationships"].FirstOrDefault();
                switch (searchItem.ToLower())
                {
                    case "d":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "DIRECTOR") == "Y");
                        break;
                    case "e":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "EMPLOYEE") == "Y");
                        break;
                    case "i":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "INSIDER") == "Y");
                        break;
                    case "s":
                        // eqd-> ems_equityholder_data.section16insider
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER") == "Y");
                        break;
                    case "o":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG") == "Y");
                        break;
                    case "t":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT").ToInt() > 10);
                        break;
                    case "r":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "NAMEDEXECUTIVE") != "Y");
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "DIRECTOR") != "Y");
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "INSIDER") != "Y");
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG") != "Y");
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "RELATIONSHIPTOCOMPANYCODE") == "E");
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER") != "Y");
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT").ToInt() <= 10);
                        break;
                    case "n":
                        //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "relationshiptocompanycode") == "N");
                        break;
                }
            }

            if (filters.ContainsKey("residenceState"))
            {
                var lookupId = filters["residenceState"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("residenceDistrict"))
            {
                var lookupId = filters["residenceDistrict"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("workState"))
            {
                var lookupId = filters["workState"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("workDistrict"))
            {
                var lookupId = filters["workDistrict"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }

            if (filters.ContainsKey("department"))
            {
                var lookupId = filters["department"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("section"))
            {
                var lookupId = filters["section"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 3) == lookupId);
            }
            if (filters.ContainsKey("branch"))
            {
                var lookupId = filters["branch"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 4) == lookupId);
            }
            if (filters.ContainsKey("title"))
            {
                var lookupId = filters["title"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 7) == lookupId);
            }
            if (filters.ContainsKey("experienceGroup"))
            {
                var lookupId = filters["experienceGroup"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 20) == lookupId);
            }
            if (filters.ContainsKey("subsidiary"))
            {
                var lookupId = filters["subsidiary"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 23) == lookupId);
            }
            if (filters.ContainsKey("securityHolderCategory"))
            {
                var lookupId = filters["securityHolderCategory"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 18) == lookupId);
            }
            if (filters.ContainsKey("citizenship"))
            {
                var id = filters["citizenship"].FirstOrDefault();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "CITIZENSHIPCOUNTRYCODE", "Y") == id);
            }
            if (filters.ContainsKey("compensationSource"))
            {
                var id = filters["compensationSource"].FirstOrDefault();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP_NULL(x.EQUITYHOLDERID, comparisonDate, "COMPENSATIONSOURCECOUNTRYCODE", "Y") == id);
            }
            if (filters.ContainsKey("expatriateTaxStatus"))
            {
                var id = filters["expatriateTaxStatus"].FirstOrDefault();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "EXPATRIATETAXSTATUSLOOKUPID", "Y") == id);
            }

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                //predicate = predicate.And(x => searchItems.Contains(x.EQUITYHOLDERID));
            }
            if (filters.ContainsKey("firstName") && filters["firstName"].Count > 0)
            {
                var searchItem = filters["firstName"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.FIRSTNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("middleName") && filters["middleName"].Count > 0)
            {
                var searchItem = filters["middleName"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.MIDDLENAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("lastName") && filters["lastName"].Count > 0)
            {
                var searchItem = filters["lastName"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.LASTNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolderCode") && filters["equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolderCode"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("ownerName") && filters["ownerName"].Count > 0)
            {
                var searchItem = filters["ownerName"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.OWNERNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("displayName") && filters["displayName"].Count > 0)
            {
                var searchItem = filters["displayName"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.FIRSTNAME.ToLower().Contains(searchItem) || x.MIDDLENAME.ToLower().Contains(searchItem) || x.LASTNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("nickName") && filters["nickName"].Count > 0)
            {
                var searchItem = filters["nickName"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.NICKNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("emailAddress") && filters["emailAddress"].Count > 0)
            {
                var searchItem = filters["emailAddress"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.EMAILADDRESS.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("referenceField") && filters["referenceField"].Count > 0)
            {
                var searchItem = filters["referenceField"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.REFERENCEFIELD.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("dateOfBirth") && filters["dateOfBirth"].Count == 2)
            {
                var startDate = filters["dateOfBirth"][0].ToDateTime();
                var endDate = filters["dateOfBirth"][1].ToDateTime();
                //predicate = predicate.And(x => x.DATEOFBIRTH >= startDate && x.DATEOFBIRTH <= endDate);
            }
            if (filters.ContainsKey("retirementEligibilityDate") && filters["retirementEligibilityDate"].Count == 2)
            {
                var startDate = filters["retirementEligibilityDate"][0].ToDateTime();
                var endDate = filters["retirementEligibilityDate"][1].ToDateTime();
                //predicate = predicate.And(x => x.RETELIGIBILITYDATE >= startDate && x.RETELIGIBILITYDATE <= endDate);
            }
            if (filters.ContainsKey("transferAgentAccountNumber") && filters["transferAgentAccountNumber"].Count > 0)
            {
                var searchItem = filters["transferAgentAccountNumber"].FirstOrDefault();
                //predicate = predicate.And(x => x.TRANSFERAGENTACCOUNTNUMBER == searchItem);
            }
            if (filters.ContainsKey("comments") && filters["comments"].Count > 0)
            {
                var searchItem = filters["comments"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.PARTICIPANTCOMMENT.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolderInfo.securityHolderGroup") && filters["equityHolderInfo.securityHolderGroup"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.securityHolderGroup"].FirstOrDefault()?.ToLower();
                //predicate = predicate.And(x => x.SECURITYHOLDERGROUP.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolderInfo.securityHolderCategory") && filters["equityHolderInfo.securityHolderCategory"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.securityHolderCategory"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.SecurityHolderCategory && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.SecurityHolderCategory) ?? 0));
            }
            if (filters.ContainsKey("equityHolderInfo.annualSalary") && filters["equityHolderInfo.annualSalary"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.annualSalary"].FirstOrDefault();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "ANNUALSALARY") == searchItem);
            }
            if (filters.ContainsKey("equityHolderInfo.compensationSource") && filters["equityHolderInfo.compensationSource"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.compensationSource"].ToList();
                //predicate = predicate.And(x => searchItems.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP_NULL(x.EQUITYHOLDERID, comparisonDate, "COMPENSATIONSOURCECOUNTRYCODE", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.citizenship") && filters["equityHolderInfo.citizenship"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.citizenship"].ToList();
                //predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "CITIZENSHIPCOUNTRYCODE", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.exerciseTaxTreatment") && filters["equityHolderInfo.exerciseTaxTreatment"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.exerciseTaxTreatment"].ToList();
                //predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "EXERCISETAXTREATMENTLOOKUPID", "Y")));
            }
            if (filters.ContainsKey("equityHolderInfo.expatriateTaxStatus") && filters["equityHolderInfo.expatriateTaxStatus"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.expatriateTaxStatus"].ToList();
                //predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "EXPATRIATETAXSTATUSLOOKUPID", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.homeCountry") && filters["equityHolderInfo.homeCountry"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.homeCountry"].ToList();
                //predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "HOMECOUNTRYLOOKUPID", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.hostCountry") && filters["equityHolderInfo.hostCountry"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.hostCountry"].ToList();
                //predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "HOSTCOUNTRYLOOKUPID", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.is10b51") && filters["equityHolderInfo.is10b51"].Count == 1)
            {
                var searchItem = filters["equityHolderInfo.is10b51"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.relationship") && filters["equityHolderCompanyInfo.relationship"].Count > 0)
            {
                var searchItem = filters["equityHolderCompanyInfo.relationship"].FirstOrDefault();
                searchItem = searchItem == "Employee" ? "E" : "N";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "RELATIONSHIPTOCOMPANYCODE") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.status") && filters["equityHolderCompanyInfo.status"].Count > 0)
            {
                var searchItem = filters["equityHolderCompanyInfo.status"].FirstOrDefault();
                searchItem = searchItem == "Terminated" ? "T" : "A";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "STATUSCODE") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.title") && filters["equityHolderCompanyInfo.title"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.title"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.JobTitle) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.department") && filters["equityHolderCompanyInfo.department"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.department"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Department && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.Department) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.branch") && filters["equityHolderCompanyInfo.branch"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.branch"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Branch && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.Branch) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.section") && filters["equityHolderCompanyInfo.section"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.section"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Section && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.Section) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.subsidiary") && filters["equityHolderCompanyInfo.subsidiary"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.subsidiary"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.SubsidiaryCode) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.taxEntityCode") && filters["equityHolderCompanyInfo.taxEntityCode"].Count > 0)
            {
                var searchItem = filters["equityHolderCompanyInfo.taxEntityCode"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => x.EMS_EQUITYHOLDER_TAX_ENTITY.Any(y => y.TAXENTITYID == searchItem));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.experienceGroup") && filters["equityHolderCompanyInfo.experienceGroup"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.experienceGroup"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.ExperienceGroup) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.hireDate") && filters["equityHolderCompanyInfo.hireDate"].Count == 2)
            {
                var startDate = filters["equityHolderCompanyInfo.hireDate"][0].ToDateTime();
                var endDate = filters["equityHolderCompanyInfo.hireDate"][1].ToDateTime();
                //predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) >= startDate && OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) <= endDate);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.terminationDate") && filters["equityHolderCompanyInfo.terminationDate"].Count == 2)
            {
                var startDate = filters["equityHolderCompanyInfo.terminationDate"][0].ToDateTime();
                var endDate = filters["equityHolderCompanyInfo.terminationDate"][1].ToDateTime();
                //predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) >= startDate && OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) <= endDate);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.terminationType") && filters["equityHolderCompanyInfo.terminationType"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.terminationType"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                //predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.TerminationReason) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isBlackoutInsider") && filters["equityHolderCompanyInfo.isBlackoutInsider"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isBlackoutInsider"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "INSIDER") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isSection16Insider") && filters["equityHolderCompanyInfo.isSection16Insider"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isSection16Insider"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isOfficer") && filters["equityHolderCompanyInfo.isOfficer"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isOfficer"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isNamedExecutive") && filters["equityHolderCompanyInfo.isNamedExecutive"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isNamedExecutive"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "NAMEDEXECUTIVE") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isOver10PercentOwner") && filters["equityHolderCompanyInfo.isOver10PercentOwner"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isOver10PercentOwner"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "10.5" : "0";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isDirector") && filters["equityHolderCompanyInfo.isDirector"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isDirector"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "DIRECTOR") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.suspendAwardVestUponTerm") && filters["equityHolderCompanyInfo.suspendAwardVestUponTerm"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.suspendAwardVestUponTerm"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                //predicate = predicate.And(x => x.SUSPENDVESTUPONTERM == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.ownershipPercent") && filters["equityHolderCompanyInfo.ownershipPercent"].Count > 0)
            {
                var searchItem = filters["equityHolderCompanyInfo.ownershipPercent"].FirstOrDefault();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT") == searchItem);
            }


            return predicate.ToString();
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, bool>> BuildFilterPredicate(Dictionary<string, List<string>> filters, DateTime asOfDate, int companyId)
        {
            var comparisonDate = asOfDate.Date;
            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();

            // status 
            if (filters.ContainsKey("status"))
            {
                List<string> acceptableItems = filters["status"].ToList();
                if (acceptableItems.Count == 1)
                {
                    var acceptableStatus = acceptableItems.First();
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_EQH_STATUS(x.EQUITYHOLDERID, comparisonDate) == acceptableStatus);
                }
                else
                {
                    predicate = predicate.And(x => acceptableItems.Contains(OracleFunctions.F_WRAP_EQH_STATUS(x.EQUITYHOLDERID, comparisonDate)));
                }
            }


            if (filters.ContainsKey("searchEquityholder"))
            {
                var searchItem = filters["searchEquityholder"].FirstOrDefault();
                predicate =
                    predicate.And(
                        x =>
                            x.EQUITYHOLDERCODE.ToLower().Contains(searchItem.ToLower()) || x.FIRSTNAME.ToLower().Contains(searchItem.ToLower()) ||
                            x.MIDDLENAME.ToLower().Contains(searchItem.ToLower()) || x.LASTNAME.ToLower().Contains(searchItem.ToLower()) || x.OWNERNAME.ToLower().Contains(searchItem.ToLower()));
            }

            if (filters.ContainsKey("searchBy") && filters.ContainsKey("searchText"))
            {
                var searchBy = filters["searchBy"].FirstOrDefault();
                var searchText = filters["searchText"].FirstOrDefault();
                if (searchBy.Equals("equityHolderCode"))
                {
                    predicate = predicate.And(x => x.EQUITYHOLDERCODE.Contains(searchText));
                }
                else if (searchBy.Equals("name"))
                {
                    predicate = predicate.And(x => x.FIRSTNAME.Contains(searchText) || x.LASTNAME.Contains(searchText));
                }
                else if (searchBy.Equals("taxid"))
                {
                    // function decrypt from F_DECRYPT
                    //predicate = predicate.And(x => OracleFunctions.F_DECRYPT(x.TAXID).Contains(searchText));
                }
            }
            if (filters.ContainsKey("dob"))
            {
                var str = filters["dob"].FirstOrDefault();
                var dateObj = JsonConvert.DeserializeObject<DateSearch>(str);
                if (dateObj.OnDate.HasValue)
                    predicate = predicate.And(x => x.DATEOFBIRTH == dateObj.OnDate.Value.Date);
                if (dateObj.BeforeDate.HasValue)
                    predicate = predicate.And(x => x.DATEOFBIRTH > dateObj.BeforeDate.Value.Date);
                if (dateObj.AfterDate.HasValue)
                    predicate = predicate.And(x => x.DATEOFBIRTH < dateObj.AfterDate.Value.Date);
                if (dateObj.BetweenStart.HasValue && dateObj.BetweenEnd.HasValue)
                    predicate = predicate.And(x => x.DATEOFBIRTH > dateObj.BetweenStart.Value.Date && x.DATEOFBIRTH < dateObj.BetweenEnd.Value.Date);
            }

            if (filters.ContainsKey("hireDate"))
            {
                var str = filters["hireDate"].FirstOrDefault();
                var dateObj = JsonConvert.DeserializeObject<DateSearch>(str);
                if (dateObj.OnDate.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) == dateObj.OnDate.Value.Date);
                if (dateObj.BeforeDate.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BeforeDate.Value.Date);
                if (dateObj.AfterDate.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.AfterDate.Value.Date);
                if (dateObj.BetweenStart.HasValue && dateObj.BetweenEnd.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BetweenStart.Value.Date && OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.BetweenEnd.Value.Date);
            }

            if (filters.ContainsKey("terminationDate"))
            {
                var str = filters["terminationDate"].FirstOrDefault();
                var dateObj = JsonConvert.DeserializeObject<DateSearch>(str);
                if (dateObj.OnDate.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) == dateObj.OnDate.Value.Date);
                if (dateObj.BeforeDate.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BeforeDate.Value.Date);
                if (dateObj.AfterDate.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.AfterDate.Value.Date);
                if (dateObj.BetweenStart.HasValue && dateObj.BetweenEnd.HasValue)
                    predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) > dateObj.BetweenStart.Value.Date && OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) < dateObj.BetweenEnd.Value.Date);
            }

            if (filters.ContainsKey("relationships"))
            {
                var searchItem = filters["relationships"].FirstOrDefault();
                switch (searchItem.ToLower())
                {
                    case "d":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "DIRECTOR") == "Y");
                        break;
                    case "e":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "EMPLOYEE") == "Y");
                        break;
                    case "i":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "INSIDER") == "Y");
                        break;
                    case "s":
                        // eqd-> ems_equityholder_data.section16insider
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER") == "Y");
                        break;
                    case "o":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG") == "Y");
                        break;
                    case "t":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT").ToInt() > 10);
                        break;
                    case "r":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "NAMEDEXECUTIVE") != "Y");
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "DIRECTOR") != "Y");
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "INSIDER") != "Y");
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG") != "Y");
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "RELATIONSHIPTOCOMPANYCODE") == "E");
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER") != "Y");
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT").ToInt() <= 10);
                        break;
                    case "n":
                        predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "relationshiptocompanycode") == "N");
                        break;
                }
            }

            if (filters.ContainsKey("residenceState"))
            {
                var lookupId = filters["residenceState"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("residenceDistrict"))
            {
                var lookupId = filters["residenceDistrict"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("workState"))
            {
                var lookupId = filters["workState"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("workDistrict"))
            {
                var lookupId = filters["workDistrict"].FirstOrDefault().ToInt();
                //predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }

            if (filters.ContainsKey("department"))
            {
                var lookupId = filters["department"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 2) == lookupId);
            }
            if (filters.ContainsKey("section"))
            {
                var lookupId = filters["section"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 3) == lookupId);
            }
            if (filters.ContainsKey("branch"))
            {
                var lookupId = filters["branch"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 4) == lookupId);
            }
            if (filters.ContainsKey("title"))
            {
                var lookupId = filters["title"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 7) == lookupId);
            }
            if (filters.ContainsKey("experienceGroup"))
            {
                var lookupId = filters["experienceGroup"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 20) == lookupId);
            }
            if (filters.ContainsKey("subsidiary"))
            {
                var lookupId = filters["subsidiary"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 23) == lookupId);
            }
            if (filters.ContainsKey("securityHolderCategory"))
            {
                var lookupId = filters["securityHolderCategory"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, 18) == lookupId);
            }
            if (filters.ContainsKey("citizenship"))
            {
                var id = filters["citizenship"].FirstOrDefault();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "CITIZENSHIPCOUNTRYCODE", "Y") == id);
            }
            if (filters.ContainsKey("compensationSource"))
            {
                var id = filters["compensationSource"].FirstOrDefault();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP_NULL(x.EQUITYHOLDERID, comparisonDate, "COMPENSATIONSOURCECOUNTRYCODE", "Y") == id);
            }
            if (filters.ContainsKey("expatriateTaxStatus"))
            {
                var id = filters["expatriateTaxStatus"].FirstOrDefault();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "EXPATRIATETAXSTATUSLOOKUPID", "Y") == id);
            }

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EQUITYHOLDERID));
            }
            if (filters.ContainsKey("firstName") && filters["firstName"].Count > 0)
            {
                var searchItem = filters["firstName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.FIRSTNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("middleName") && filters["middleName"].Count > 0)
            {
                var searchItem = filters["middleName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.MIDDLENAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("lastName") && filters["lastName"].Count > 0)
            {
                var searchItem = filters["lastName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.LASTNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolderCode") && filters["equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolderCode"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EQUITYHOLDERCODE.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("ownerName") && filters["ownerName"].Count > 0)
            {
                var searchItem = filters["ownerName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.OWNERNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("displayName") && filters["displayName"].Count > 0)
            {
                var searchItem = filters["displayName"].FirstOrDefault()?.ToLower();
                searchItem = searchItem?.Replace(",", "");

                string[] itemAry = searchItem.Trim().Split(' ');

                foreach (string item in itemAry)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        var searchItemTrimmed = item.Trim();
                        predicate =
                            predicate.And(
                                x =>
                                    x.FIRSTNAME.ToLower().Contains(searchItemTrimmed) ||
                                    x.MIDDLENAME.ToLower().Contains(searchItemTrimmed) ||
                                    x.LASTNAME.ToLower().Contains(searchItemTrimmed));
                    }
                }
            }
            if (filters.ContainsKey("nickName") && filters["nickName"].Count > 0)
            {
                var searchItem = filters["nickName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.NICKNAME.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("emailAddress") && filters["emailAddress"].Count > 0)
            {
                var searchItem = filters["emailAddress"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.EMAILADDRESS.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("referenceField") && filters["referenceField"].Count > 0)
            {
                var searchItem = filters["referenceField"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.REFERENCEFIELD.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("dateOfBirth") && filters["dateOfBirth"].Count == 2)
            {
                var startDate = filters["dateOfBirth"][0].ToDateTime();
                var endDate = filters["dateOfBirth"][1].ToDateTime();
                predicate = predicate.And(x => x.DATEOFBIRTH >= startDate && x.DATEOFBIRTH <= endDate);
            }
            if (filters.ContainsKey("retirementEligibilityDate") && filters["retirementEligibilityDate"].Count == 2)
            {
                var startDate = filters["retirementEligibilityDate"][0].ToDateTime();
                var endDate = filters["retirementEligibilityDate"][1].ToDateTime();
                predicate = predicate.And(x => x.RETELIGIBILITYDATE >= startDate && x.RETELIGIBILITYDATE <= endDate);
            }
            if (filters.ContainsKey("transferAgentAccountNumber") && filters["transferAgentAccountNumber"].Count > 0)
            {
                var searchItem = filters["transferAgentAccountNumber"].FirstOrDefault();
                predicate = predicate.And(x => x.TRANSFERAGENTACCOUNTNUMBER == searchItem);
            }
            if (filters.ContainsKey("comments") && filters["comments"].Count > 0)
            {
                var searchItem = filters["comments"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.PARTICIPANTCOMMENT.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolderInfo.securityHolderGroup") && filters["equityHolderInfo.securityHolderGroup"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.securityHolderGroup"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.SECURITYHOLDERGROUP.ToLower().Contains(searchItem));
            }
            if (filters.ContainsKey("equityHolderInfo.securityHolderCategory") && filters["equityHolderInfo.securityHolderCategory"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.securityHolderCategory"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.SecurityHolderCategory && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.SecurityHolderCategory) ?? 0));
            }
            if (filters.ContainsKey("equityHolderInfo.annualSalary") && filters["equityHolderInfo.annualSalary"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.annualSalary"].FirstOrDefault();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "ANNUALSALARY") == searchItem);
            }
            if (filters.ContainsKey("equityHolderInfo.compensationSource") && filters["equityHolderInfo.compensationSource"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.compensationSource"].ToList();
                predicate = predicate.And(x => searchItems.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP_NULL(x.EQUITYHOLDERID, comparisonDate, "COMPENSATIONSOURCECOUNTRYCODE", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.citizenship") && filters["equityHolderInfo.citizenship"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.citizenship"].ToList();
                predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "CITIZENSHIPCOUNTRYCODE", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.exerciseTaxTreatment") && filters["equityHolderInfo.exerciseTaxTreatment"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.exerciseTaxTreatment"].ToList();
                predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "EXERCISETAXTREATMENTLOOKUPID", "Y")));
            }
            if (filters.ContainsKey("equityHolderInfo.expatriateTaxStatus") && filters["equityHolderInfo.expatriateTaxStatus"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.expatriateTaxStatus"].ToList();
                predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "EXPATRIATETAXSTATUSLOOKUPID", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.homeCountry") && filters["equityHolderInfo.homeCountry"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.homeCountry"].ToList();
                predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "HOMECOUNTRYLOOKUPID", "N")));
            }
            if (filters.ContainsKey("equityHolderInfo.hostCountry") && filters["equityHolderInfo.hostCountry"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.hostCountry"].ToList();
                predicate = predicate.And(x => searchItem.Contains(OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(x.EQUITYHOLDERID, comparisonDate, "HOSTCOUNTRYLOOKUPID", "N")));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.relationship") && filters["equityHolderCompanyInfo.relationship"].Count > 0)
            {
                var acceptableItems = new List<string>();
                filters["equityHolderCompanyInfo.relationship"].ForEach(item =>
                {
                    switch (item)
                    {
                        case "Employee":
                            acceptableItems.Add("E");
                            break;
                        case "Non-Employee":
                            acceptableItems.Add("N");
                            break;
                        case "Shareholder":
                            acceptableItems.Add("S");
                            break;
                        default:
                            acceptableItems.Add("E");
                            break;
                    }
                });

                var predicateOr = PredicateBuilder.False<EMS_EQUITYHOLDER>();

                acceptableItems.ForEach(item =>
                {
                    predicateOr =
                        predicateOr.Or(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "RELATIONSHIPTOCOMPANYCODE") == item);
                });

                predicate = predicate.And(predicateOr);
            }

            // status 
            if (filters.ContainsKey("equityHolderCompanyInfo.status") && filters["equityHolderCompanyInfo.status"].Count > 0)
            {
                var acceptableItems = new List<string>();
                filters["equityHolderCompanyInfo.status"].ForEach(item =>
                {
                    switch (item)
                    {
                        case "Terminated":
                            acceptableItems.Add("T");
                            break;
                        case "Active":
                            acceptableItems.Add("A");
                            break;
                        case "Transferred":
                            acceptableItems.Add("R");
                            break;
                        case "LeaveOfAbsence":
                            acceptableItems.Add("L");
                            break;
                        default:
                            acceptableItems.Add("A");
                            break;
                    }
                });

                var predicateOr = PredicateBuilder.False<EMS_EQUITYHOLDER>();

                acceptableItems.ForEach(item =>
                {
                    predicateOr =
                        predicateOr.Or(x => OracleFunctions.F_WRAP_EQH_STATUS(x.EQUITYHOLDERID, comparisonDate) == item);
                });

                predicate = predicate.And(predicateOr);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.title") && filters["equityHolderCompanyInfo.title"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.title"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.JobTitle) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.department") && filters["equityHolderCompanyInfo.department"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.department"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Department && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.Department) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.branch") && filters["equityHolderCompanyInfo.branch"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.branch"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Branch && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.Branch) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.section") && filters["equityHolderCompanyInfo.section"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.section"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.Section && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.Section) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.subsidiary") && filters["equityHolderCompanyInfo.subsidiary"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.subsidiary"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.SubsidiaryCode) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.taxEntityCode") && filters["equityHolderCompanyInfo.taxEntityCode"].Count > 0)
            {
                var searchItem = filters["equityHolderCompanyInfo.taxEntityCode"].FirstOrDefault().ToInt();
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER_TAX_ENTITY.Any(y => y.TAXENTITYID == searchItem));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.experienceGroup") && filters["equityHolderCompanyInfo.experienceGroup"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.experienceGroup"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.ExperienceGroup) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.hireDate") && filters["equityHolderCompanyInfo.hireDate"].Count == 2)
            {
                var startDate = filters["equityHolderCompanyInfo.hireDate"][0].ToDateTime();
                var endDate = filters["equityHolderCompanyInfo.hireDate"][1].ToDateTime();
                predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) >= startDate && OracleFunctions.F_WRAP_PKG_EQH_HIRE_DATE(x.EQUITYHOLDERID, comparisonDate) <= endDate);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.terminationDate") && filters["equityHolderCompanyInfo.terminationDate"].Count == 2)
            {
                var startDate = filters["equityHolderCompanyInfo.terminationDate"][0].ToDateTime();
                var endDate = filters["equityHolderCompanyInfo.terminationDate"][1].ToDateTime();
                predicate = predicate.And(x => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) >= startDate && OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(x.EQUITYHOLDERID, comparisonDate) <= endDate);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.terminationType") && filters["equityHolderCompanyInfo.terminationType"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.terminationType"].ToList();
                var codes = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason && searchItems.Contains(x.VALUE) && x.COMPANYID == companyId)
                        .Select(x => x.LOOKUPID)
                        .ToList();
                predicate = predicate.And(x => codes.Contains(OracleFunctions.F_EMS_EQH_LOOKUP_ID(x.EQUITYHOLDERID, comparisonDate, (int)LookupCategory.TerminationReason) ?? 0));
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isBlackoutInsider") && filters["equityHolderCompanyInfo.isBlackoutInsider"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isBlackoutInsider"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "INSIDER") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isSection16Insider") && filters["equityHolderCompanyInfo.isSection16Insider"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isSection16Insider"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isOfficer") && filters["equityHolderCompanyInfo.isOfficer"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isOfficer"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isNamedExecutive") && filters["equityHolderCompanyInfo.isNamedExecutive"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isNamedExecutive"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "NAMEDEXECUTIVE") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isOver10PercentOwner") && filters["equityHolderCompanyInfo.isOver10PercentOwner"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isOver10PercentOwner"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "10.5" : "0";
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isDirector") && filters["equityHolderCompanyInfo.isDirector"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isDirector"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "DIRECTOR") == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.suspendAwardVestUponTerm") && filters["equityHolderCompanyInfo.suspendAwardVestUponTerm"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.suspendAwardVestUponTerm"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                predicate = predicate.And(x => x.SUSPENDVESTUPONTERM == searchItem);
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.ownershipPercent") && filters["equityHolderCompanyInfo.ownershipPercent"].Count > 0)
            {
                var searchItem = filters["equityHolderCompanyInfo.ownershipPercent"].FirstOrDefault();
                predicate = predicate.And(x => OracleFunctions.F_EMS_EQH_LAST_VAL(x.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT") == searchItem);
            }

            if (filters.ContainsKey("validBrokerageAccount") && filters["validBrokerageAccount"].Count == 1)
            {
                var filterValue = filters["validBrokerageAccount"].FirstOrDefault();
                var searchItem = string.IsNullOrWhiteSpace(filterValue)
                    ? 0
                    : filterValue.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

                predicate = predicate.And(x => OracleFunctions.F_PART_BROKERAGE_ACCT_COUNT(x.COMPANYID, x.EQUITYHOLDERID) == searchItem);
            }

            return predicate;

        }

        [Trace]
        private string ParseEqhSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            switch (sortCol)
            {
                case "displayName": return "DisplayName";
                case "firstName": return "Firstname";
                case "middleName": return "MiddleName";
                case "lastName": return "Lastname";
                case "equityHolderCode": return "EquityHolderCode";
                case "ownerName": return "OwnerName";
                case "nickName": return "NickName";
                case "emailAddress": return "Email";
                case "referenceField": return "RefField";
                case "dateOfBirth": return "DateOfBirth";
                case "retirementEligibilityDate": return "RetirementEligibilityDate";
                case "transferAgentAccountNumber": return "TransferAgentAcctNbr";
                case "comments": return "Comments";
                case "equityHolderInfo.securityHolderGroup": return "SecurityHolderGroup";
                case "equityHolderInfo.securityHolderCategory": return "SecurityHolderCategory";
                case "equityHolderInfo.annualSalary": return "Salary";
                case "equityHolderInfo.compensationSource": return "CompensationSource";
                case "equityHolderInfo.citizenship": return "CitizenshipCountry";
                case "equityHolderInfo.exerciseTaxTreatment": return "ExerciseTaxTreatment";
                case "equityHolderInfo.expatriateTaxStatus": return "ExpatriateTaxStatus";
                case "equityHolderInfo.homeCountry": return "HomeCountry";
                case "equityHolderInfo.hostCountry": return "HostCountry";
                case "equityHolderInfo.is10b51": return "Is10b51";
                case "equityHolderCompanyInfo.relationship": return "RelationshipToCompanyCode";
                case "equityHolderCompanyInfo.status": return "StatusCode";
                case "equityHolderCompanyInfo.title": return "Title";
                case "equityHolderCompanyInfo.department": return "Department";
                case "equityHolderCompanyInfo.branch": return "Branch";
                case "equityHolderCompanyInfo.section": return "Section";
                case "equityHolderCompanyInfo.subsidiary": return "Subsidiary";
                case "equityHolderCompanyInfo.taxEntityCode": return "TaxEntityID";
                case "equityHolderCompanyInfo.experienceGroup": return "ExperienceGroup";
                case "equityHolderCompanyInfo.hireDate": return "HireDate";
                case "equityHolderCompanyInfo.terminationDate": return "TerminationDate";
                case "equityHolderCompanyInfo.terminationType": return "TerminationType";
                case "equityHolderCompanyInfo.isBlackoutInsider": return "IsBlackoutInsider";
                case "equityHolderCompanyInfo.isSection16Insider": return "IsSection16Insider";
                case "equityHolderCompanyInfo.isOfficer": return "IsOfficer";
                case "equityHolderCompanyInfo.isNamedExecutive": return "IsExec";
                case "equityHolderCompanyInfo.isOver10PercentOwner": return "OwnershipPercent";
                case "equityHolderCompanyInfo.isDirector": return "IsDirector";
                case "equityHolderCompanyInfo.suspendAwardVestUponTerm": return "SuspendVestOnTerm";
                case "equityHolderCompanyInfo.ownershipPercent": return "OwnershipPercent";
                case "payrollSiteId": return "PAYROLLSITEID";
                case "payrollLocation": return "PAYROLLLOCATION";
                case "prohibitEsppLongShares": return "ProhibitEsppLongShares";
                case "prohibitOptionLongShares": return "ProhibitOptionLongShares";
                case "prohibitRsLongShares": return "ProhibitRsLongShares";
                default: return "DisplayName";
            }
        }

        [Trace]
        private List<EquityHolder> QueryEquityHolders(DateTime asOfDate, int pageSize, int page, Expression<Func<EMS_EQUITYHOLDER, bool>> predicate, int? equityholderId = null, int? userId = null, string sortColumn = "Id", bool sortDescending = false)
        {

            var comparisonDate = asOfDate.Date;

            var baseEntities = context.EMS_EQUITYHOLDERS.AsExpandable().Where(predicate);

            //must use cross joins to figure out max AsOfDate, as Oracle11g does not support APPLY
            var entities = (from e in baseEntities // base table
                                                   //from t in e.EMS_EQUITYHOLDER_TAX_ENTITY.Where(y => y.ASOFDATE == context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(x => x.ASOFDATE <= comparisonDate).Max(x => x.ASOFDATE)).DefaultIfEmpty()//tax entity
                            select new
                            {
                                Id = e.EQUITYHOLDERID,
                                CompanyId = e.COMPANYID,
                                Firstname = e.FIRSTNAME,
                                MiddleName = e.MIDDLENAME,
                                Lastname = e.LASTNAME,
                                EquityHolderCode = e.EQUITYHOLDERCODE,
                                OwnerName = e.OWNERNAME,
                                NickName = e.NICKNAME,
                                Email = e.EMAILADDRESS,
                                RefField = e.REFERENCEFIELD,
                                DateOfBirth = e.DATEOFBIRTH,
                                RetirementEligibilityDate = e.RETELIGIBILITYDATE,
                                TaxRetirementEligibilityDate = e.TAXATIONREDATE,
                                TransferAgentAcctNbr = e.TRANSFERAGENTACCOUNTNUMBER,
                                Comments = e.PARTICIPANTCOMMENT,
                                UserId = e.USERID,
                                SuspendVestOnTerm = e.SUSPENDVESTUPONTERM,
                                SecurityHolderGroup = e.SECURITYHOLDERGROUP,
                                ProhibitEsppLongShares = e.PROHIBITESPPLONGSHARES,
                                ProhibitOptionLongShares = e.PROHIBITOPTIONLONGSHARES,
                                ProhibitRsLongShares = e.PROHIBITRSLONGSHARES,
                                PreClearanceRequired = e.PRECLEARANCEREQD,
                                ValidBrokerageAccounts = OracleFunctions.F_PART_BROKERAGE_ACCT_COUNT(e.COMPANYID, e.EQUITYHOLDERID),
                                AccActivationSetting = e.ACCACTIVATIONSETTING,

                                //sub components of an equityholder
                                HomeCountry = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(e.EQUITYHOLDERID, comparisonDate, "HOMECOUNTRYLOOKUPID", "N"),
                                HostCountry = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(e.EQUITYHOLDERID, comparisonDate, "HOSTCOUNTRYLOOKUPID", "N"),
                                CitizenshipCountry = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(e.EQUITYHOLDERID, comparisonDate, "CITIZENSHIPCOUNTRYCODE", "N"),
                                CompensationSource = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP_NULL(e.EQUITYHOLDERID, comparisonDate, "COMPENSATIONSOURCECOUNTRYCODE", "N"),
                                ExpatriateTaxStatus = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(e.EQUITYHOLDERID, comparisonDate, "EXPATRIATETAXSTATUSLOOKUPID", "N"),
                                ExerciseTaxTreatment = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(e.EQUITYHOLDERID, comparisonDate, "EXERCISETAXTREATMENTLOOKUPID", "Y"),
                                TaxGroup = OracleFunctions.F_EMS_EQH_LAST_VAL_LOOKUP(e.EQUITYHOLDERID, comparisonDate, "TAXGROUPLOOKUPID", "Y"),
                                SecurityHolderCategory = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPID == e.SECURITYHOLDERCATEGORYID).Max(x => x.VALUE),

                                IsSection16Insider = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "SECTION16INSIDER"),
                                IsBlackoutInsider = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "INSIDER"),
                                IsOfficer = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "OFFICERFLAG"),
                                IsExec = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "NAMEDEXECUTIVE"),
                                OwnershipPercent = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "OWNERSHIPPERCENT"),
                                IsDirector = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "DIRECTOR"),
                                Relationship = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "RELATIONSHIPTOCOMPANYCODE"),
                                Salary = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "ANNUALSALARY"),
                                StatusCode = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, "STATUSCODE"),
                                Is10b51 = OracleFunctions.F_EMS_EQH_LAST_VAL(e.EQUITYHOLDERID, comparisonDate, nameof(EMS_EQUITYHOLDER_DATA.FLAG10B51)),

                                // "A" is a magic string meaning hired. They can be term'd then rehired, so we want the oldest "hired" date after any terms (if any)
                                HireDate = OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(e.EQUITYHOLDERID, "A", comparisonDate),
                                // "T" is a magic string meaning terminated. We need to know the most recent time when this happened.
                                TerminationDate = OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(e.EQUITYHOLDERID, comparisonDate),
                                TerminationType = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPID == OracleFunctions.F_WRAP_PKG_EQH_TERM_TYPE(e.EQUITYHOLDERID, comparisonDate))
                                         .Select(x => x.VALUE).FirstOrDefault() ?? "",
                                TerminationTypeId = (int?)OracleFunctions.F_WRAP_PKG_EQH_TERM_TYPE(e.EQUITYHOLDERID, comparisonDate),
                                // 7 is a magic number for Job Title
                                Title = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                        x.ASOFDATE ==
                                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                            y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                        x.EQUITYHOLDERID == e.EQUITYHOLDERID &&
                                        x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                TitleAsOf = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),
                                // 4 is a magic number for Branch
                                Branch = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                        x.ASOFDATE ==
                                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                            y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.Branch && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                        x.EQUITYHOLDERID == e.EQUITYHOLDERID &&
                                        x.LOOKUPCATEGORYID == (int)LookupCategory.Branch).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                BranchAsOf = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.Branch && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),

                                // 3 is a magic number for Section
                                Section = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                        x.ASOFDATE ==
                                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                            y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.Section && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                        x.EQUITYHOLDERID == e.EQUITYHOLDERID &&
                                        x.LOOKUPCATEGORYID == (int)LookupCategory.Section).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                SectionAsOf = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.Section && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),

                                //  23 is a magic number for subsidiary
                                Subsidiary = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                        x.ASOFDATE ==
                                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                            y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                        x.EQUITYHOLDERID == e.EQUITYHOLDERID &&
                                        x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                SubsidiaryAsOf = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.SubsidiaryCode && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),

                                TaxEntityID = context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(x => x.ASOFDATE == context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                        x.EQUITYHOLDERID == e.EQUITYHOLDERID).Max(x => x.TAXENTITYID),
                                TaxEntityIDAsOf = context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),



                                // 20 is a magic number for experience group
                                ExperienceGroup = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x =>
                                        x.ASOFDATE ==
                                        context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(
                                            y => y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE) &&
                                        x.EQUITYHOLDERID == e.EQUITYHOLDERID &&
                                        x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                ExperienceGroupAsOf = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.ExperienceGroup && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),

                                // 2 is a magic number in Oracle meaning department
                                Department = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.ASOFDATE ==
                                            context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(y => y.EQUITYHOLDERID == x.EQUITYHOLDERID
                                                                                    && y.LOOKUPCATEGORYID == (int)LookupCategory.Department
                                                                                    && y.ASOFDATE <= comparisonDate).Max(y => y.ASOFDATE)
                                            && x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.Department).Max(x => x.BS__LOOKUP_VALUE.VALUE),
                                DepartmentAsOf = context.EMS_EQUITYHOLDER_LOOKUP_CATEG.Where(x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.LOOKUPCATEGORYID == (int)LookupCategory.Department && x.ASOFDATE <= comparisonDate).Max(x => (DateTime?)x.ASOFDATE),

                                Beneficiaries = e.EQUITYHOLDER_COMPANY_CONTACTS.Select(x1 => new EquityHolderBeneficiary()
                                {
                                    Contact = new CompanyContact()
                                    {
                                        AuthType = x1.COMPANY_CONTACT.RecipientAuthType,
                                        ContactInfoId = (int)x1.COMPANY_CONTACT.CONTACTINFOID,
                                        Email = x1.COMPANY_CONTACT.ContactInfo.EMAILADDRESS,
                                        FirstName = x1.COMPANY_CONTACT.ContactInfo.FIRSTNAME,
                                        Id = (int)x1.COMPANY_CONTACT.ID,
                                        IsActive = x1.COMPANY_CONTACT.ISACTIVE == "Y",
                                        LastName = x1.COMPANY_CONTACT.ContactInfo.LASTNAME,
                                        Phone = x1.COMPANY_CONTACT.ContactInfo.CELLPHONE,
                                    },
                                    Lookup = new LookupValueDomain()
                                    {
                                        Id = (int)x1.LOOKUPID,
                                        Value = x1.LOOKUP_VALUE.VALUE,
                                    }
                                }),
                            }).Sort(sortColumn, sortDescending);

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            var translator = new EquityHolderEnumTranslator();

            var equityHolders = new List<EquityHolder>();
            foreach (var entity in materializedEntities)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.Id.ToInt();
                eqh.CompanyId = entity.CompanyId.ToInt();
                eqh.FirstName = entity.Firstname ?? "";
                eqh.MiddleName = entity.MiddleName ?? "";
                eqh.LastName = entity.Lastname ?? "";
                eqh.EquityHolderCode = entity.EquityHolderCode ?? "";
                eqh.OwnerName = entity.OwnerName ?? "";
                eqh.NickName = entity.NickName ?? "";
                eqh.EmailAddress = entity.Email ?? "";
                eqh.ReferenceField = entity.RefField ?? "";
                eqh.DateOfBirth = entity.DateOfBirth?.Date;
                eqh.RetirementEligibilityDate = entity.RetirementEligibilityDate?.Date;
                eqh.TaxationREDate = entity.TaxRetirementEligibilityDate?.Date;
                eqh.TransferAgentAccountNumber = entity.TransferAgentAcctNbr ?? "";
                eqh.Comments = entity.Comments ?? "";
                eqh.UserId = entity.UserId.HasValue ? entity.UserId.Value.ToInt() : 0;
                eqh.AsOfDate = comparisonDate;
                eqh.ValidBrokerageAccount = entity.ValidBrokerageAccounts == 1;
                eqh.PreClearanceRequired = !string.IsNullOrWhiteSpace(entity.PreClearanceRequired) &&
                    entity.PreClearanceRequired.Equals("Y", StringComparison.OrdinalIgnoreCase);
                eqh.AccActivationSetting = entity.AccActivationSetting;

                eqh.ProhibitEsppLongShares = !string.IsNullOrWhiteSpace(entity.ProhibitEsppLongShares) &&
                    entity.ProhibitEsppLongShares.Equals("Y", StringComparison.OrdinalIgnoreCase);
                eqh.ProhibitOptionLongShares = !string.IsNullOrWhiteSpace(entity.ProhibitOptionLongShares) &&
                    entity.ProhibitOptionLongShares.Equals("Y", StringComparison.OrdinalIgnoreCase);
                eqh.ProhibitRsLongShares = !string.IsNullOrWhiteSpace(entity.ProhibitRsLongShares) &&
                    entity.ProhibitRsLongShares.Equals("Y", StringComparison.OrdinalIgnoreCase);

                eqh.Beneficiaries = entity.Beneficiaries.ToList();

                //NOTE: no ideas why some dates are assigned with comparisonDate. I know, but since it does cause problems 'so far', we are not changing to those for safety.
                eqh.EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
                eqh.EquityHolderCompanyInfo.IsSection16Insider = (entity.IsSection16Insider ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsSection16InsiderAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsBlackoutInsider = (entity.IsBlackoutInsider ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsDirector = (entity.IsDirector ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsDirectorAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsNamedExecutive = (entity.IsExec ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsNamedExecutiveAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsOfficer = (entity.IsOfficer ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsOfficerAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Relationship = translator.TranslateEquityHolderRelationship(entity.Relationship ?? "E");
                eqh.EquityHolderCompanyInfo.RelationshipAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.OwnershipPercent = entity.OwnershipPercent.ToDecimal();
                eqh.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Status = translator.TranslateEquityHolderStatus(entity.StatusCode ?? "A");
                eqh.EquityHolderCompanyInfo.StatusAsOf = entity.HireDate.HasValue && entity.TerminationDate.HasValue ? new DateTime(Math.Max(entity.HireDate.Value.Ticks, entity.TerminationDate.Value.Ticks)) : comparisonDate;
                eqh.EquityHolderCompanyInfo.Title = entity.Title ?? "";
                eqh.EquityHolderCompanyInfo.TitleAsOf = entity.TitleAsOf;
                eqh.EquityHolderCompanyInfo.Department = entity.Department ?? "";
                eqh.EquityHolderCompanyInfo.DepartmentAsOf = entity.DepartmentAsOf;
                eqh.EquityHolderCompanyInfo.Branch = entity.Branch ?? "";
                eqh.EquityHolderCompanyInfo.BranchAsOf = entity.BranchAsOf;
                eqh.EquityHolderCompanyInfo.Section = entity.Section ?? "";
                eqh.EquityHolderCompanyInfo.SectionAsOf = entity.SectionAsOf;
                eqh.EquityHolderCompanyInfo.Subsidiary = entity.Subsidiary ?? "";
                eqh.EquityHolderCompanyInfo.SubsidiaryAsOf = entity.SubsidiaryAsOf;
                eqh.EquityHolderCompanyInfo.TaxEntityID = entity.TaxEntityID.ToInt();
                eqh.EquityHolderCompanyInfo.TaxEntityIDAsOf = entity.TaxEntityIDAsOf;
                eqh.EquityHolderCompanyInfo.ExperienceGroup = entity.ExperienceGroup ?? "";
                eqh.EquityHolderCompanyInfo.ExperienceGroupAsOf = entity.ExperienceGroupAsOf;
                eqh.EquityHolderCompanyInfo.HireDate = entity.HireDate;
                eqh.EquityHolderCompanyInfo.HireDateAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TerminationDate = entity.TerminationDate;
                eqh.EquityHolderCompanyInfo.TerminationDateAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TerminationType = entity.TerminationType ?? "";
                eqh.EquityHolderCompanyInfo.TerminationTypeAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TerminationTypeId = entity.TerminationTypeId ?? 0;
                eqh.EquityHolderCompanyInfo.SuspendAwardVestUponTerm = entity.SuspendVestOnTerm == "Y";

                eqh.EquityHolderInfo = new EquityHolderInfo();
                eqh.EquityHolderInfo.SecurityHolderGroup = entity.SecurityHolderGroup ?? "";
                eqh.EquityHolderInfo.SecurityHolderGroupAsOf = comparisonDate;
                eqh.EquityHolderInfo.SecurityHolderCategory = entity.SecurityHolderCategory ?? "";
                eqh.EquityHolderInfo.SecurityHolderCategoryAsOf = comparisonDate;
                eqh.EquityHolderInfo.AnnualSalary = entity.Salary.ToDecimal();
                var annualSalary = GetAnnualSalaryHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (annualSalary != null)
                {
                    eqh.EquityHolderInfo.AnnualSalaryAsOf = annualSalary.AsOfDate;
                }
                eqh.EquityHolderInfo.CompensationSource = entity.CompensationSource ?? "--None--";
                eqh.EquityHolderInfo.Is10b51 = entity.Is10b51 == "Y";
                var lastIs10b51 = GetLatestAsOf10b51(eqh.Id, eqh.CompanyId, DateTime.Now);
                if (lastIs10b51 != null)
                {
                    eqh.EquityHolderInfo.Is10b51AsOf = lastIs10b51.AsOfDate;
                }
                var compensationSource = GetCompensationSourcesHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (compensationSource != null)
                {
                    eqh.EquityHolderInfo.CompensationSourceAsOf = compensationSource.AsOfDate;
                }

                eqh.EquityHolderInfo.Citizenship = entity.CitizenshipCountry ?? "";
                var citizenship = GetCitizenshipHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (citizenship != null)
                {
                    eqh.EquityHolderInfo.CitizenshipAsOf = citizenship.AsOfDate;
                }
                eqh.EquityHolderInfo.ExerciseTaxTreatment = entity.ExerciseTaxTreatment ?? "";
                var exerciseTaxTreatment = GetExerciseTaxTreatmentHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (exerciseTaxTreatment != null)
                {
                    eqh.EquityHolderInfo.ExerciseTaxTreatmentAsOf = exerciseTaxTreatment.AsOfDate;
                }

                eqh.EquityHolderInfo.TaxGroup = entity.TaxGroup ?? "";
                var taxGroup = GetTaxGroupHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (taxGroup != null)
                {
                    eqh.EquityHolderInfo.TaxGroupAsOf = taxGroup.AsOfDate;
                }

                eqh.EquityHolderInfo.ExpatriateTaxStatus = entity.ExpatriateTaxStatus ?? "";
                var expatriateTaxStatus = GetExpatriateTaxStatusHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (expatriateTaxStatus != null)
                {
                    eqh.EquityHolderInfo.ExpatriateTaxStatusAsOf = expatriateTaxStatus.AsOfDate;
                }
                eqh.EquityHolderInfo.HomeCountry = entity.HomeCountry ?? "";
                var homeCountry = GetHomeCountryHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (homeCountry != null)
                {
                    eqh.EquityHolderInfo.HomeCountryAsOf = homeCountry.AsOfDate;

                }
                eqh.EquityHolderInfo.HostCountry = entity.HostCountry ?? "";
                var hostCountry = GetHostCountryHistory(eqh.Id, eqh.CompanyId).LastOrDefault();
                if (hostCountry != null)
                {
                    eqh.EquityHolderInfo.HostCountryAsOf = hostCountry.AsOfDate;

                }

                // date cleanup
                if (eqh.DateOfBirth?.Year < 1910)
                {
                    eqh.DateOfBirth = null;
                }

                if (eqh.RetirementEligibilityDate?.Year < 1910)
                {
                    eqh.RetirementEligibilityDate = null;
                }
                if (eqh.TaxationREDate?.Year < 1910)
                {
                    eqh.TaxationREDate = null;
                }

                if (eqh.EquityHolderCompanyInfo.HireDate == null && pageSize == 1)
                {
                    var oldest =
                        context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == eqh.Id)
                            .OrderBy(x => x.ASOFDATE)
                            .Take(1);
                    eqh.EquityHolderCompanyInfo.HireDate = oldest.First().ASOFDATE;
                }

                if (equityholderId.HasValue || userId.HasValue)
                {
                    if (userId.HasValue) equityholderId = entity.Id.ToInt();

                    //var connecterId = context.Database.SqlQuery<int?>($"select pkg_ems_broker_interface.f_get_default_connector({eqh.CompanyId}) from dual").FirstOrDefault();

                    //if (connecterId.HasValue && connecterId > 0)
                    //{
                    //    var brokers =
                    //        context.EMS_CONNECTORS.Where(a => a.CONNECTORID == connecterId && a.CONNECTORTYPEID == 1)
                    //            .Select(a => new {BrokerName = a.BS__EMS_COMPANY.COMPANYNAME}).ToList();

                    //    if (brokers.Any(a =>new List<string> {"Fidelity Investments Corporate Account", "BAML"}.Contains(a.BrokerName)))
                    //    {

                    var controls =
                    (from obj in
                        context.EMS_WEB_SITE_OBJECTS.Where(
                            a =>
                                a.COMPANYID == entity.CompanyId && a.OBJECTTYPE.Equals("F") &&
                                a.OBJECTGROUP.Equals("ems_optionee_user_codes"))
                     join control in context.EMS_WEB_SITE_OBJECT_CTLS on obj.OBJECTID equals control.OBJECTID
                     select new
                     {
                         Id = obj.OBJECTID,
                         ControlKey = obj.OBJECTKEY,
                         LabelValue = obj.OBJECTVALUE,
                         ControlType = control.CONTROLTYPE,
                         IsRequired = control.ISREQUIRED,
                         DefaultValue = control.DEFAULTVALUE,
                         ControlValues = control.CONTROLVALUES,
                         TextType = control.TEXTTYPE,
                         IsChecked = control.ISCHECKED
                     }).OrderBy(a => a.Id).ToList();

                    var code =
                        context.EMS_OPTIONEE_USER_CODES.FirstOrDefault(a => a.EQUITYHOLDERID == equityholderId) ??
                        new EMS_OPTIONEE_USER_CODES();
                    var userCodes = new List<UserCodes>();

                    controls.ForEach(control =>
                    {
                        var userCode = new UserCodes();
                        userCode.Id = control.Id.ToInt();
                        userCode.ObjectKey = control.ControlKey;
                        userCode.ObjectValue = control.LabelValue;
                        userCode.IsRequired = control.IsRequired.Equals("T");
                        switch (control.ControlKey)
                        {
                            case "USERCODE1":
                                LoadUserCodeData(userCode, code.USERCODE1, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE2":
                                LoadUserCodeData(userCode, code.USERCODE2, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE3":
                                LoadUserCodeData(userCode, code.USERCODE3, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE4":
                                LoadUserCodeData(userCode, code.USERCODE4, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE5":
                                LoadUserCodeData(userCode, code.USERCODE5, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE6":
                                LoadUserCodeData(userCode, code.USERCODE6, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE7":
                                LoadUserCodeData(userCode, code.USERCODE7, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE8":
                                LoadUserCodeData(userCode, code.USERCODE8, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE9":
                                LoadUserCodeData(userCode, code.USERCODE9, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE10":
                                LoadUserCodeData(userCode, code.USERCODE10, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            case "USERCODE11":
                                LoadUserCodeData(userCode, code.USERCODE11, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                            default:
                                LoadUserCodeData(userCode, code.USERCODE12, control.ControlType,
                                    control.DefaultValue,
                                    control.TextType, control.IsChecked);
                                break;
                        }
                        userCodes.Add(userCode);
                    });

                    // Default values will not have a web site object record but the user code values still need to be displayed
                    if (code.USERCODE1 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE1"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE1", ObjectValue = "PARTICIPANT FIELD 1", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE1 });
                    }
                    if (code.USERCODE2 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE2"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE2", ObjectValue = "PARTICIPANT FIELD 2", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE2 });
                    }
                    if (code.USERCODE3 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE3"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE3", ObjectValue = "PARTICIPANT FIELD 3", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE3 });
                    }
                    if (code.USERCODE4 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE4"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE4", ObjectValue = "PARTICIPANT FIELD 4", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE4 });
                    }
                    if (code.USERCODE5 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE5"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE5", ObjectValue = "PARTICIPANT FIELD 5", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE5 });
                    }
                    if (code.USERCODE6 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE6"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE6", ObjectValue = "PARTICIPANT FIELD 6", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE6 });
                    }
                    if (code.USERCODE7 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE7"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE7", ObjectValue = "PARTICIPANT FIELD 7", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE7 });
                    }
                    if (code.USERCODE8 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE8"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE8", ObjectValue = "PARTICIPANT FIELD 8", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE8 });
                    }
                    if (code.USERCODE9 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE9"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE9", ObjectValue = "PARTICIPANT FIELD 9", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE9 });
                    }
                    if (code.USERCODE10 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE10"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE10", ObjectValue = "PARTICIPANT FIELD 10", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE10 });
                    }
                    if (code.USERCODE11 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE11"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE11", ObjectValue = "PARTICIPANT FIELD 11", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE11 });
                    }
                    if (code.USERCODE12 != null && !userCodes.Any(x => x.ObjectKey == "USERCODE12"))
                    {
                        userCodes.Add(new UserCodes() { ObjectKey = "USERCODE12", ObjectValue = "PARTICIPANT FIELD 12", ControlType = "text", IsRequired = false, ValueFromCode = code.USERCODE12 });
                    }

                    eqh.EquityHolderBrokerData = new EquityHolderBrokerData();
                    if (userCodes.Any())
                    {
                        eqh.EquityHolderBrokerData.UserCodes = userCodes;
                    }
                    //    }
                    //}
                }

                equityHolders.Add(eqh);
            }

            return equityHolders;
        }

        [Trace]
        private void LoadUserCodeData(UserCodes userCode, string code, string controlType, string defaultValue, string textType, string isChecked)
        {
            //TODO: this only works for check box and text box. needs to be updated for all the option
            if (controlType.Equals("C"))
            {
                userCode.ControlType = "checkbox";
                //userCode.CheckboxValueFromCode = code?.Equals("T") ?? (isChecked?.Equals("T") ?? false);
                userCode.CheckboxValueFromCode = code != null
                    ? code.Equals("T") || code.Equals("true")
                    : (isChecked?.Equals("T") ?? false);
            }

            if (controlType.Equals("T") || string.IsNullOrEmpty(userCode.ControlType))
            {
                userCode.ControlType = "text";
                userCode.ValueFromCode = code ?? defaultValue;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="equityholderId"></param>
        /// <param name="reportDate"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult GetEquityholderReport(int companyId, int equityholderId, DateTime asOfDate)
        {
            ReportResult result = new ReportResult();
            result.ColumnInformation = ReportHeaders();

            using (var ctx = context.Database.Connection)
            {
                ctx.Open();
                var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
                int term = 0;

                DateTime? reportOrTermDate = asOfDate;

                var headerInfo = GetEquityholderStatementHeader(companyId, equityholderId, asOfDate);

                if (headerInfo == null)
                {
                    result.ReportData = null;
                    result.Messages.Add("The report has no data");
                }
                result.HeaderInfo = headerInfo;

                //if termination before reportenddate, then use termination date as the asOfDate
                if (headerInfo?.TermDate != null && headerInfo?.TermDate <= asOfDate)
                {
                    reportOrTermDate = headerInfo.TermDate;
                    term = 1;
                }

                var sqlQuery = GetEquityholderStatementQuery();

                var conn = context.Database.Connection as OracleConnection;
                using (var cmd = new OracleCommand(sqlQuery, conn))
                {
                    cmd.Parameters.Add("ReportOrTermDate", OracleDbType.Date).Value = reportOrTermDate;
                    cmd.Parameters.Add("companyid", OracleDbType.Int32).Value = companyId;
                    cmd.Parameters.Add("equityholderid", OracleDbType.Int32).Value = equityholderId;
                    cmd.Parameters.Add("term", OracleDbType.Int32).Value = term;
                    cmd.BindByName = true;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            result.ReportDataSet = SafeLoad(reader, result);
                        }
                        reader.Close();
                    }
                }

                ctx.Close();
            }
            return result;
        }

        [Trace]
        private List<ReportColumnInformation> ReportHeaders()
        {
            var colInfoList = new List<ReportColumnInformation>();
            colInfoList.Add(NewColumnInfo("grantnumber", "Grant<br>Number", "text", "center", "N", 1));
            colInfoList.Add(NewColumnInfo("grantdate", "Grant<br>Date", "date", "center", "N", 2));
            colInfoList.Add(NewColumnInfo("stockoptionplanname", "Plan<br>Name", "text", "left", "N", 3));
            colInfoList.Add(NewColumnInfo("optiontypecode", "Option<br>Type", "text", "center", "N", 4));
            colInfoList.Add(NewColumnInfo("grantprice", "Exercise<br>Price", "dec6", "right", "N", 5));
            colInfoList.Add(NewColumnInfo("sharesgranted", "Shares<br>Granted", "dec0", "right", "Y", 6));
            colInfoList.Add(NewColumnInfo("sharesexercised", "Shares<br>Exercised", "dec0", "right", "Y", 7));
            colInfoList.Add(NewColumnInfo("vestingstopdate", "Vesting<br>Stop Date", "date", "right", "N", 8));
            colInfoList.Add(NewColumnInfo("sharesexercisable", "Shares<br>Exercisable", "dec0", "right", "Y", 9));
            colInfoList.Add(NewColumnInfo("originalgrantprice", "Original.<br>Exercise<br>Price", "dec6", "right", "N", 10));
            colInfoList.Add(NewColumnInfo("totalprice", "Total<br>Price", "cur2", "right", "Y", 11));
            colInfoList.Add(NewColumnInfo("lastdatetoexercise", "Last Date<br>To Exercise", "date", "center", "N", 12));
            return colInfoList;
        }

        [Trace]
        private ReportColumnInformation NewColumnInfo(string colName, string colHeading, string colTypeCode, string colAlign, string subTotal, int sort)
        {
            return new ReportColumnInformation
            {
                SqlColumnName = colName,
                ColumnHeading = colHeading,
                ColumnAlignmentCode = colAlign,
                SubTotalFlag = subTotal,
                ColumnTypeCode = colTypeCode,
                ShowOnReport = true,
                SortOrder = sort.ToString()
            };
        }

        [Trace]
        private DataSet SafeLoad(IDataReader reader, ReportResult result)
        {
            // 1. Build up dictionary with columns and datatype/precision on them.
            var columnType = result.ColumnInformation.ToSafeDictionary(x => x.SqlColumnName.ToLower(), x => x.ColumnTypeCode, x => x.SqlColumnName != null);


            // 2. Build up new Data Table
            var dt = new DataTable("closingStatementData");
            result.ColumnInformation.ForEach(x => dt.Columns.Add(x.SqlColumnName.ToLower(), typeof(string)));
            dt.Columns.Add("isSummary", typeof(bool));

            // 3. subtotal columns for summary row
            var subTotalColumns = result.ColumnInformation.Where(x => x.SubTotalFlag == "Y").Select(x => x.SqlColumnName.ToLower()).ToArray();
            var summaryRow = dt.NewRow();
            summaryRow["isSummary"] = true;
            //summaryRow[0] = "Totals";

            // 4. final DataSet
            var ds = new DataSet();

            // 5. Loop through reader
            while (reader.Read())
            {
                var row = dt.NewRow();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.ColumnName == "isSummary")
                    {
                        row[col.ColumnName] = false;
                        continue;
                    }
                    var value = reader[col.ColumnName] == DBNull.Value ? "" : reader[col.ColumnName].ToString();
                    try
                    {
                        var valueDisplay = "";

                        // Format as TXT, DECIMAL, CURRENCY, SSN, OR DATE
                        if (!String.IsNullOrWhiteSpace(value) && columnType.ContainsKey(col.ColumnName.ToLower()))
                        {
                            var dataInfo = columnType[col.ColumnName.ToLower()];
                            value = (dataInfo == "text" || dataInfo.Substring(0, 3) == "cur") ? value : value.GetFormattedValue(dataInfo);
                            valueDisplay = (dataInfo == "text") ? value : value.GetFormattedValue(dataInfo);
                        }
                        // summary row
                        if (subTotalColumns.Contains(col.ColumnName))
                        {
                            summaryRow[col.ColumnName] = summaryRow[col.ColumnName].ToString().Length > 0 ?
                                (Decimal.Parse(summaryRow[col.ColumnName].ToString()) + Decimal.Parse(value.ToString())).ToString()
                                : value;
                        }
                        else
                        {
                            summaryRow[col.ColumnName] = "";
                        }

                        row[col.ColumnName] = valueDisplay;
                    }
                    catch
                    {
                        row[col.ColumnName] = value;
                    }
                }


                dt.Rows.Add(row);
            }

            foreach (DataColumn col in dt.Columns)
            {
                var value = summaryRow[col.ColumnName].ToString();

                if (value != "" && col.ColumnName != "isSummary")
                {
                    var dataInfo = columnType[col.ColumnName.ToLower()];

                    summaryRow[col.ColumnName] = dataInfo == "text" ? value : value.GetFormattedValue(dataInfo);

                }
            }

            summaryRow[0] = "Totals";

            dt.Rows.Add(summaryRow);
            ds.Tables.Add(dt);
            return ds;
        }

        [Trace]
        private EquityholderStatementHeader GetEquityholderStatementHeader(int companyId, int equityholderId, DateTime asOfDate)
        {
            var entities = (from c in context.BS__EMS_COMPANIES
                            join eqh in context.EMS_EQUITYHOLDERS on c.COMPANYID equals eqh.COMPANYID
                            join eql in context.EMS_EQUITYHOLDER_LOCATIONS on eqh.EQUITYHOLDERID equals eql.EQUITYHOLDERID into temp3
                            from eql in temp3.DefaultIfEmpty()
                            join td in (from eqhd in context.EMS_EQUITYHOLDER_DATA
                                        where eqhd.EQUITYHOLDERID == equityholderId
                                            && eqhd.STATUSCODE == "T"
                                            //&& eqhd.ASOFDATE <= asOfDate
                                            && eqhd.ASOFDATE > (context.EMS_EQUITYHOLDER_DATA
                                                                        .Where(x => x.EQUITYHOLDERID == eqhd.EQUITYHOLDERID
                                                                                && x.ASOFDATE <= asOfDate
                                                                                && x.STATUSCODE != "T")
                                                                                .Max(x => x.ASOFDATE))
                                        group eqhd by eqhd.EQUITYHOLDERID into geqhd
                                        select new
                                        {
                                            EquityholderId = geqhd.Key,
                                            TermDate = geqhd.Min(x => x.ASOFDATE)
                                        }) on eqh.EQUITYHOLDERID equals td.EquityholderId into temp2
                            from td in temp2.DefaultIfEmpty()
                            join lv in context.BS__LOOKUP_VALUES
                                    on OracleFunctions.F_EMS_EQH_LOOKUP_ID(eqh.EQUITYHOLDERID, asOfDate, 2) equals lv.LOOKUPID into temp
                            from lv in temp.DefaultIfEmpty()
                            where c.COMPANYID == companyId
                            && eqh.EQUITYHOLDERID == equityholderId
                            && (eql.EQUITYHOLDERID == null || eql.LOCATIONTYPECODE == "R")
                            select new EquityholderStatementHeader
                            {
                                Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(eqh.EQUITYHOLDERID, "H", null, null),
                                AddressLine1 = eql.ADDRESSLINE1 ?? "",
                                AddressLine2 = eql.ADDRESSLINE2 ?? "",
                                City = eql.CITY,
                                State = eql.STATEORPROVINCECODE,
                                ZipCode = eql.POSTALCODE,
                                Department = lv.VALUE,
                                EquityholderCode = eqh.EQUITYHOLDERCODE,
                                TermDate = td.TermDate
                            });

            return entities.FirstOrDefault();
        }

        [Trace]
        private string GetEquityholderStatementQuery()
        {
            #region EF - linq query 
            //var stockOptionExercises = (from sox in context.BS__EMS_STOCK_OPTION_EXERCISES
            //                                   .Where(x => x.STATUS != "M" && x.STATUS != "P" && x.STATUS != "C" && x.TRANSCODE == "EXER"
            //                                           && !context.BS__EMS_OPTION_GRANTS
            //                                               .Where(gr => gr.COMPANYID == companyId && gr.EQUITYHOLDERID == equityholderId)
            //                                               .Select(gr => gr.GRANTID).Contains(x.GRANTID))
            //          group sox by sox.GRANTID into soxgrp
            //          select new
            //          {
            //              GrantId = soxgrp.Key,
            //              ExercisePrice = soxgrp.Min(x => x.EXERCISEPRICE),
            //              SharesExercised = soxgrp.Max(x => x.SHARESEXERCISED)
            //          });

            //var grants = (from g in context.BS__EMS_OPTION_GRANTS
            //              join p in context.BS__EMS_STOCK_OPTION_PLANS
            //                    on g.STOCKOPTIONPLANID equals p.STOCKOPTIONPLANID into tempP
            //              from p in tempP.DefaultIfEmpty()
            //              join sox in stockOptionExercises
            //                    on g.GRANTID equals sox.GrantId into tempSox
            //              from sox in tempSox.DefaultIfEmpty()
            //              where g.COMPANYID == companyId
            //              && g.EQUITYHOLDERID == equityholderId
            //              && g.STATUS == "A"
            //              select new
            //              {
            //                  GrantNumber = OracleFunctions.F_BS__EMS_FMT_GRANT_NUMBER(g.GRANTID),
            //                  GrantDate = g.GRANTDATE,
            //                  StockOptionPlanName = p.STOCKOPTIONPLANNAME,
            //                  //OptionTypeCode = OracleFunctions.G_EMS_GET_OPTION_TYPE(g.OPTIONTYPECODE),
            //                  GrantPrice = g.GRANTPRICE,
            //                  OriginalGrantPrice = g.ORIGINALGRANTPRICE,
            //                  SharesGranted = g.SHARESGRANTED,
            //                  SharesExercised = sox.SharesExercised,
            //                  SharesForfeited = OracleFunctions.F_WRAP_OPTION_SHARES_CANCELLED(g.GRANTID, DateTime.Now.Date, "CANT"),
            //                  //VestingStopDate = OracleFunctions.F_EMS_LAST_VEST_DATE(g.VESTINGSCHEDULEID, g.VESTINGSTARTDATE, asOfDate),
            //                  SharesExercisable = OracleFunctions.F_EMS_GET_EXERCISABLE_SHARES(g.GRANTID, DateTime.Now.Date),
            //                  SharesExpiredDate = g.SHARESEXPIREDDATE == null ? new DateTime(3000,1,1) :
            //                                        g.SHARESEXPIREDDATE < new DateTime(3000, 1, 1) ? g.SHARESEXPIREDDATE : new DateTime(3000, 1, 1),
            //                  LastDateToExercise = g.EXPIRATIONDATE == null ? new DateTime(3000, 1, 1) :
            //                                        g.EXPIRATIONDATE < new DateTime(3000, 1, 1) ? g.EXPIRATIONDATE : new DateTime(3000, 1, 1)
            //              });

            //var grantList = (from g in grants
            //                 orderby g.GrantDate
            //                 select new EquityholderStatement
            //                 {
            //                     GrantNumber = g.GrantNumber,
            //                     GrantDate = g.GrantDate,
            //                     StockOptionPlanName = g.StockOptionPlanName,
            //                     //OptionTypeCode = g.OptionTypCode,
            //                     GrantPrice = g.GrantPrice,
            //                     SharesGranted = g.SharesGranted,
            //                     SharesExercised = g.SharesExercised,
            //                     //VestingStopDate = g.VestingStopDate,
            //                     SharesExercisable = g.SharesExercisable,
            //                     OriginalGrantPrice = g.OriginalGrantPrice,
            //                     TotalPrice = g.SharesExercisable == null ? Math.Round((double)(0*g.GrantPrice), 2) : Math.Round((double)(g.SharesExercisable* g.GrantPrice), 2),
            //                     LastDateToExercise = g.LastDateToExercise
            //                 }).ToList();

            //return grantList;
            #endregion

            var sqlQuery = @"select grantnumber,grantdate,stockoptionplanname,optiontypecode,grantprice,
                                sharesgranted,nvl(sharesexercised,0) sharesexercised, 
                                (case when :term=1 and sharesvested=0 then
                                      null
                                   else 
                                      vestingstopdate
                                end) as vestingstopdate,
                                sharesexercisable sharesexercisable,  originalgrantprice,
                                round(nvl(sharesexercisable,0)*grantprice,2) as totalprice, lastdatetoexercise 
                            from(      
                                select F_BS__EMS_FMT_GRANT_NUMBER(g.grantid) as grantnumber,grantdate,p.stockoptionplanname, 
                                F_EMS_GET_OPTION_TYPE(g.optiontypecode) as optiontypecode, g.grantprice, g.originalgrantprice, 
                                    sharesgranted,sharesexercised,PKG_EMS_OPTION_CANCELLATION.f_shares_cancelled(g.grantid, sysdate, 'CANT') sharesforfeited, 
                                    F_EMS_LAST_VEST_DATE(g.vestingscheduleid, g.vestingstartdate, :ReportOrTermDate)  as vestingstopdate,
                                    F_EMS_GET_EXERCISABLE_SHARES(g.grantid, sysdate) sharesexercisable,
                                    least(nvl(g.sharesexpireddate, to_date('1/1/3000','mm/dd/yyyy')), nvl(g.expirationdate, to_date('1/1/3000','mm/dd/yyyy'))) as lastdatetoexercise,
                                    f_ems_shares_vested(g.vestingscheduleid, g.vestingstartdate, :ReportOrTermDate, sharesgranted, p.vestrounding, securityid, 1, to_date('01/01/1700','MM/DD/YYYY')) as sharesvested  
                                from bs__ems_option_grant g,
                                bs__ems_stock_option_plan p,
                               (select grantid,min(exerciseprice) as exerciseprice,sum(sharesexercised) as sharesexercised
                                from bs__ems_stock_option_exercise 
                                where grantid in (select grantid from bs__ems_option_grant
                                                  where companyid = :companyid 
                                                    and equityholderid=:equityholderid) 
                                  and status not in ('M', 'P', 'C') and nvl(transcode, 'EXER') = 'EXER' 
                                group by grantid) ex
                                where g.stockoptionplanid = p.stockoptionplanid 
                                  and g.grantid=ex.grantid(+)
                                  and g.companyid=:companyid
                                  and g.equityholderid=:equityholderid
                                  and status in ('A')) 
                             order by grantdate";

            return sqlQuery;
        }

        [Trace]
        private Dictionary<int, string> GetCitizenship(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetExpatriateTaxStatus()
        {
            var lookup = (int)LookupCategory.ExpatriateTaxStatus;
            var data =
                context.BS__LOOKUP_VALUES.Where(
                    x =>
                        x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = x.DESCRIPTION // not value
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetCompensationSources(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetExerciseTaxTreatments()
        {
            var lookup = (int)LookupCategory.ExerciseTaxTreatment;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = x.VALUE
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetHomeCountries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetHostCountries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetTitles(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.JobTitle, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetTerminationTypes()
        {
            var lookup = (int)LookupCategory.TerminationReason;
            var data =
                    context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == lookup)
                        .Select(x => new
                        {
                            Id = (int)x.LOOKUPID,
                            Description = x.VALUE
                        }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetDepartments(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Department, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetBranches(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Branch, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetSections(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Section, true, companyId);
            return data;
        }

        [Trace]
        public Dictionary<int, string> GetSecurityHolderCategories(int companyId)
        {
            var lookup = (int)LookupCategory.SecurityHolderCategory;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = x.VALUE // not description 
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetSubsidiaries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.SubsidiaryCode, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetTaxEntityCodes(int companyId)
        {
            var raw = context.EMS_TAX_ENTITIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                Id = (int)x.TAXENTITYID,
                Description = x.TAXENTITYDESCRIPTION
            }).ToDictionary(x => x.Id, x => x.Description);

            return raw;
        }

        [Trace]
        private Dictionary<int, string> GetUserCodes(int companyId)
        {
            var result = new Dictionary<int, string>();

            result.Add(1, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE1 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE1).Distinct().ToArray()));

            result.Add(2, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE2 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE2).Distinct().ToArray()));

            result.Add(3, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE3 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE3).Distinct().ToArray()));

            result.Add(4, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE4 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE4).Distinct().ToArray()));

            result.Add(5, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE5 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE5).Distinct().ToArray()));

            result.Add(6, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE6 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE6).Distinct().ToArray()));

            result.Add(7, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE7 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE7).Distinct().ToArray()));

            result.Add(8, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE8 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE8).Distinct().ToArray()));

            result.Add(9, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                            join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                            where code.USERCODE9 != null && equityholder.COMPANYID == companyId
                                            select code.USERCODE9).Distinct().ToArray()));

            result.Add(10, string.Join(",", (from code in context.EMS_OPTIONEE_USER_CODES
                                             join equityholder in context.EMS_EQUITYHOLDERS on code.EQUITYHOLDERID equals equityholder.EQUITYHOLDERID
                                             where code.USERCODE10 != null && equityholder.COMPANYID == companyId
                                             select code.USERCODE10).Distinct().ToArray()));

            return result;
        }

        private Dictionary<string, string> GetCountryCurrency(int companyId)
        {
            var data = (from co in context.BS__LOOKUP_VALUES
                        join curr in context.BS__LOOKUP_VALUES
                            on new { cid = co.COMPANYID, val = co.VALUE } equals new { cid = curr.COMPANYID, val = curr.VALUE }
                        where co.COMPANYID == companyId
                              && curr.LOOKUPCATEGORYID == 21 // 21 = CountryCurrency
                              && co.LOOKUPCATEGORYID == 6 // 6 = Country
                              && curr.DESCRIPTION != null
                        orderby co.DESCRIPTION
                        select new
                        {
                            Value = co.VALUE,
                            Description = co.DESCRIPTION,
                            CurrencyDescription = curr.DESCRIPTION
                        }).AsEnumerable().Distinct();

            var currencies = data.Select(x =>
            {
                var parts = x.CurrencyDescription.Split('|');
                return new
                {
                    Key = x.Description.ToLower(),
                    Value = parts.Length > 1 ? parts[1] : null,
                };
            });

            var dict = currencies.ToSafeDictionary(x => x.Key, x => x.Value, x => x.Key != null && !String.IsNullOrEmpty(x.Value));

            return dict;
        }

        [Trace]
        private Dictionary<int, string> GetExperienceGroups(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.ExperienceGroup, true, companyId);
            return data;
        }

        [Trace]
        private Dictionary<string, string> GetRelationships()
        {
            var data = new Dictionary<string, string>();
            data.Add("E", "Employee");
            data.Add("N", "Non-Employee");
            return data;
        }

        [Trace]
        private Dictionary<string, string> GetStatus()
        {
            var data = new Dictionary<string, string>();
            data.Add("A", "Active");
            data.Add("T", "Terminated");
            //data.Add("L", "Leave of Absence");
            //data.Add("R", "Transferred");
            return data;
        }

        [Trace]
        private Dictionary<string, string> GetAccountTypeCode()
        {
            var data = new Dictionary<string, string>();
            data.Add("X", "-- Not Designated --");
            data.Add("S", "Special Purpose");
            data.Add("F", "Full Service");
            return data;
        }

        [Trace]
        private Dictionary<string, string> GetAccountAssociationCode()
        {
            var data = new Dictionary<string, string>();
            data.Add("X", "-- Not Designated --");
            data.Add("Brokerage", "Brokerage");
            data.Add("Bank", "Bank");
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetAddressStates(int companyId)
        {
            var lookup = (int)LookupCategory.State;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = x.DESCRIPTION // value is the code
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private Dictionary<int, string> GetAddressDistricts(int companyId)
        {
            return RetrieveLookup(LookupCategory.DistrictOrRegion, true, companyId);

        }

        [Trace]
        private Dictionary<int, string> GetAddressCountries(int companyId)
        {
            var data = RetrieveLookup(LookupCategory.Country, false, companyId);
            return data;
        }

        [Trace]
        private Dictionary<int, string> RetrieveLookup(LookupCategory category, bool useValue, int companyId)
        {
            int lookup = (int)category;
            var data =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup)
                    .Select(x => new
                    {
                        Id = (int)x.LOOKUPID,
                        Description = useValue ? x.VALUE : x.DESCRIPTION
                    }).ToDictionary(x => x.Id, x => x.Description);
            return data;
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> RetrieveLookupAsFuture(LookupCategory category, int? companyId = null)
        {

            //var lookup = (int)category;

            //if(companyId.HasValue)
            //    return context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == lookup).Future();

            //return context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == lookup).Future();


            var lookup = (int)category;

            var q = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == lookup);
            if (companyId.HasValue) q = q.Where(a => a.COMPANYID == companyId);

            return q.Future();
        }

        [Trace]
        private QueryFutureEnumerable<BS__LOOKUP_VALUE> RetrieveTerminationReasonsAsFuture(int companyId)
        {
            var q = context.BS__LOOKUP_VALUES
                .Where(a => a.LOOKUPCATEGORYID == (int)LookupCategory.TerminationReason
                        && (a.COMPANYID == companyId || !a.COMPANYID.HasValue))
                .OrderBy(x => x.VALUE);

            return q.Future();
        }

        public class Dict
        {
            public int Id { get; set; }
            public string Description { get; set; }
        }


        [Trace]
        private int GetEquityholderCountUsingProc(int companyId, DateTime asOfDate)
        {

            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("inasofdate", asOfDate.Date);
            var p3 = new OracleParameter("outcount", OracleDbType.Int32, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3 };


            var sql = @"BEGIN 
                            pkg_ems_equityholder.sp_ems_get_eqh_count(incompanyid => :incompanyid,
                                             inasofdate => :inasofdate,
                                             outcount => :outcount);
                        END;";

            var result = 0;

            try
            {
                context.Database.ExecuteSqlCommand(sql, parameters);
                result = p3.Value.ToInt();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to get the total number of equityholders");
            }


            return result;

        }

        [Trace]
        private List<TempEquityholder> GetEquityholdersUsingProc(int companyId, DateTime asOfDate, int page, int pageSize, string sort, bool sortDescending, int? equityholderId = null)
        {
            var p1 = new OracleParameter("incompanyid", companyId);
            var p2 = new OracleParameter("insortcol", sort);
            var p3 = new OracleParameter("insortdir", sortDescending ? "desc" : "asc");
            var p4 = new OracleParameter("inasofdate", asOfDate.Date);
            var p5 = new OracleParameter("inequithyholderid", equityholderId);
            var p6 = new OracleParameter("inpage", page);
            var p7 = new OracleParameter("inpagesize", pageSize);
            var p8 = new OracleParameter("or_cur", OracleDbType.RefCursor, ParameterDirection.Output);
            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };

            var sql = @"BEGIN 
                            pkg_ems_equityholder.sp_ems_get_eqh_list(incompanyid => :incompanyid,
                                             insortcol => :insortcol,
                                             insortdir => :insortdir,
                                             inasofdate => :inasofdate,
                                             inequithyholderid => :inequithyholderid,
                                             inpage => :inpage,
                                             inpagesize => :inpagesize,
                                             or_cur => :or_cur);
                        END;";

            var result = new List<TempEquityholder>();

            try
            {
                result = context.Database.SqlQuery<TempEquityholder>(sql, parameters).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "error");
            }

            return result;
        }

        [Trace]
        private List<EquityHolder> QueryEquityHoldersWithSproc(DateTime asOfDate, int pageSize, int page, int companyId, string sort, bool sortDescending, int? equityholderId = null)
        {
            var comparisonDate = asOfDate.Date;

            var materializedEntities = GetEquityholdersUsingProc(companyId, asOfDate, page, pageSize, sort, sortDescending);

            var translator = new EquityHolderEnumTranslator();

            var equityholders = materializedEntities.Select(x => x.Id).ToList();
            var participantLotData = _longSharesQuery.GetHasLsLotsQry().Where(x => equityholders.Contains(x.EQUITYHOLDERID.Value)).Select(x => new
            {
                Id = (int)x.EQUITYHOLDERID,
                HasLots = x.HasLongSharesLots || x.HasCreatedLongSharesLots
            })
                .GroupBy(x => (int)x.Id)
                .ToDictionary(x => x.Key, x => x.First().HasLots);

            var equityHolders = new List<EquityHolder>();
            foreach (var entity in materializedEntities)
            {
                var eqh = new EquityHolder();
                eqh.Id = entity.Id.ToInt();
                eqh.HasLongShareLot = participantLotData.TryGetValue(entity.Id.ToInt(), out bool haslot) ? haslot : false;
                eqh.CompanyId = entity.CompanyId.ToInt();
                eqh.FirstName = entity.Firstname ?? "";
                eqh.MiddleName = entity.MiddleName ?? "";
                eqh.LastName = entity.Lastname ?? "";
                eqh.EquityHolderCode = entity.EquityHolderCode ?? "";
                eqh.OwnerName = entity.OwnerName ?? "";
                eqh.NickName = entity.NickName ?? "";
                eqh.EmailAddress = entity.Email ?? "";
                eqh.ReferenceField = entity.RefField ?? "";
                eqh.DateOfBirth = entity.DateOfBirth?.Date;
                eqh.RetirementEligibilityDate = entity.RetirementEligibilityDate?.Date;
                eqh.TransferAgentAccountNumber = entity.TransferAgentAcctNbr ?? "";
                eqh.Comments = entity.Comments ?? "";
                eqh.UserId = entity.UserId.HasValue ? entity.UserId.Value.ToInt() : 0;
                eqh.CompanyId = entity.CompanyId.ToInt();
                eqh.AsOfDate = comparisonDate;
                eqh.ValidBrokerageAccount = entity.ValidBrokerageAccounts == 1;
                eqh.PreClearanceRequired = entity.PreClearanceReqd == "Y";

                //string taxid = context.Database.SqlQuery<string>("SELECT DECRYPT(TAXID) FROM EMS_EQUITYHOLDER WHERE EQUITYHOLDERID = :EQUITYHOLDERID", eqh.Id).FirstOrDefault();
                eqh.TaxID = "XXXX";

                eqh.EquityHolderCompanyInfo = new EquityHolderCompanyInfo();
                eqh.EquityHolderCompanyInfo.IsSection16Insider = (entity.IsSection16Insider ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsSection16InsiderAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsBlackoutInsider = (entity.IsBlackoutInsider ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsBlackoutInsiderAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsDirector = (entity.IsDirector ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsDirectorAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsNamedExecutive = (entity.IsExec ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsNamedExecutiveAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.IsOfficer = (entity.IsOfficer ?? "N") == "Y";
                eqh.EquityHolderCompanyInfo.IsOfficerAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Relationship = translator.TranslateEquityHolderRelationship(entity.RelationshipToCompanyCode ?? "E");
                eqh.EquityHolderCompanyInfo.RelationshipAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.OwnershipPercent = entity.OwnershipPercent.ToDecimal();
                eqh.EquityHolderCompanyInfo.IsOver10PercentOwnerAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Status = translator.TranslateEquityHolderStatus(entity.StatusCode ?? "A");
                eqh.EquityHolderCompanyInfo.StatusAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Title = entity.Title ?? "";
                eqh.EquityHolderCompanyInfo.TitleAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Department = entity.Department ?? "";
                eqh.EquityHolderCompanyInfo.DepartmentAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Branch = entity.Branch ?? "";
                eqh.EquityHolderCompanyInfo.BranchAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Section = entity.Section ?? "";
                eqh.EquityHolderCompanyInfo.SectionAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.Subsidiary = entity.Subsidiary ?? "";
                eqh.EquityHolderCompanyInfo.SubsidiaryAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TaxEntityID = entity.TaxEntityId.ToInt();
                eqh.EquityHolderCompanyInfo.TaxEntityIDAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.ExperienceGroup = entity.ExperienceGroup ?? "";
                eqh.EquityHolderCompanyInfo.ExperienceGroupAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.HireDate = entity.HireDate;
                eqh.EquityHolderCompanyInfo.HireDateAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TerminationDate = entity.TerminationDate;
                eqh.EquityHolderCompanyInfo.TerminationDateAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TerminationType = entity.TerminationType ?? "";
                eqh.EquityHolderCompanyInfo.TerminationTypeAsOf = comparisonDate;
                eqh.EquityHolderCompanyInfo.TerminationTypeId = entity.TerminationTypeId;
                eqh.EquityHolderCompanyInfo.SuspendAwardVestUponTerm = entity.SuspendVestOnTerm == "Y";

                eqh.EquityHolderInfo = new EquityHolderInfo();
                eqh.EquityHolderInfo.SecurityHolderGroup = entity.SecurityHolderGroup ?? "";
                eqh.EquityHolderInfo.SecurityHolderGroupAsOf = comparisonDate;
                eqh.EquityHolderInfo.SecurityHolderCategory = entity.SecurityHolderCategory ?? "";
                eqh.EquityHolderInfo.SecurityHolderCategoryAsOf = comparisonDate;
                eqh.EquityHolderInfo.AnnualSalary = entity.Salary.ToDecimal();
                eqh.EquityHolderInfo.AnnualSalaryAsOf = comparisonDate;
                eqh.EquityHolderInfo.CompensationSource = entity.CompensationSource ?? "";
                eqh.EquityHolderInfo.CompensationSourceAsOf = comparisonDate;
                eqh.EquityHolderInfo.Citizenship = entity.CitizenshipCountry ?? "";
                eqh.EquityHolderInfo.CitizenshipAsOf = comparisonDate;
                eqh.EquityHolderInfo.ExerciseTaxTreatment = entity.ExerciseTaxTreatment ?? "";
                eqh.EquityHolderInfo.ExerciseTaxTreatmentAsOf = comparisonDate;
                eqh.EquityHolderInfo.ExpatriateTaxStatus = entity.ExpatriateTaxStatus ?? "";
                eqh.EquityHolderInfo.ExpatriateTaxStatusAsOf = comparisonDate;
                eqh.EquityHolderInfo.HomeCountry = entity.HomeCountry ?? "";
                eqh.EquityHolderInfo.HomeCountryAsOf = comparisonDate;
                eqh.EquityHolderInfo.HostCountry = entity.HostCountry ?? "";
                eqh.EquityHolderInfo.HostCountryAsOf = comparisonDate;
                eqh.EquityHolderInfo.Is10b51 = entity.Is10b51 == "Y";
                eqh.EquityHolderInfo.Is10b51AsOf = comparisonDate;
                eqh.ProhibitEsppLongShares = (entity.ProhibitEsppLongShares ?? "N") == "Y";
                eqh.ProhibitOptionLongShares = (entity.ProhibitOptionLongShares ?? "N") == "Y";
                eqh.ProhibitRsLongShares = (entity.ProhibitRsLongShares ?? "N") == "Y";
                eqh.PayrollSiteId = entity.PayrollSiteId;
                eqh.PayrollLocation = entity.PayrollLocation;

                // date cleanup
                if (eqh.DateOfBirth?.Year < 1910)
                    eqh.DateOfBirth = null;

                if (eqh.RetirementEligibilityDate?.Year < 1910)
                    eqh.RetirementEligibilityDate = null;

                if (eqh.EquityHolderCompanyInfo.HireDate == null && pageSize == 1)
                {
                    var oldest =
                        context.EMS_EQUITYHOLDER_DATA.Where(x => x.EQUITYHOLDERID == eqh.Id)
                            .OrderBy(x => x.ASOFDATE)
                            .Take(1);
                    eqh.EquityHolderCompanyInfo.HireDate = oldest.First().ASOFDATE;
                }
                equityHolders.Add(eqh);
            }

            return equityHolders;
        }

        /// <summary>
        /// Delete Participant history
        /// </summary>
        /// <param name="equityholderId"></param>
        /// <param name="tableCode"></param>
        /// <param name="columnName"></param>
        /// <param name="asOf"></param>
        /// <param name="locationTypecode"></param>
        /// <param name="categoryId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void DeleteParticipantHistory(int equityholderId, string tableCode, string columnName, DateTime asOf,
            string locationTypecode, int? categoryId, int userId)
        {

            var p1 = new OracleParameter("in_table_code", tableCode);
            var p2 = new OracleParameter("in_column_name", columnName);
            var p3 = new OracleParameter("in_equityholder_id", equityholderId);
            var p4 = new OracleParameter("in_asofdate", OracleDbType.Date) { Value = asOf.Date };
            var p5 = new OracleParameter("in_location_type_code", locationTypecode);
            var p6 = new OracleParameter("in_category_id", categoryId);
            var p7 = new OracleParameter("in_userid", userId);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7 };

            var sql = @"begin
                            -- Call the procedure
                            pkg_ems_equityholder.sp_ems_delete_value(in_table_code => :in_table_code,
                                                                    in_column_name => :in_column_name,
                                                                    in_equityholder_id => :in_equityholder_id,
                                                                    in_asofdate => :in_asofdate,
                                                                    in_location_type_code => :in_location_type_code,
                                                                    in_category_id => :in_category_id,
                                                                    in_userid => :in_userid);
                        end;";

            context.Database.ExecuteSqlCommand(sql, parameters);

        }


        /// <summary>
        /// get report parameters
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <returns></returns>
        [Trace]
        private List<ReportParameter> GetReportParameters(ReportFilterGraph filterGraph)
        {

            // reportParameters
            var reportParameters = new List<ReportParameter>();

            //iterate through each filter and create a list of report parameters  for filters
            foreach (var filter in filterGraph.Filters.Where(a => a.ReportFilterItems.Any()))
            {
                switch (filter.FilterType)
                {
                    case FilterType.Text:
                        reportParameters.AddRange(
                            filter.ReportFilterItems.Select(
                                filterReportFilterItem =>
                                        new ReportParameter(filter.FilterName, filterReportFilterItem.Value)));
                        break;
                    case FilterType.DateRange:
                        var isSingleDate = filter.ReportFilterItems.Count < 2;
                        if (!isSingleDate)
                        {
                            var fromDate = filter.ReportFilterItems.Count > 1
                                ? filter.ReportFilterItems.ElementAt(0).Value.ToDateTime()
                                : new DateTime(1900, 1, 1);
                            var toDate = filter.ReportFilterItems.Count > 1
                                ? (DateTime?)filter.ReportFilterItems.ElementAt(1).Value.ToDateTime()
                                : null;

                            reportParameters.Add(new ReportParameter(filter.FilterName, null, null, fromDate, toDate));
                        }
                        break;
                    case FilterType.DropDown:
                    case FilterType.Checkbox:
                    case FilterType.CheckboxDropDown:
                    case FilterType.RadioList:
                    case FilterType.SearchAndAdd:
                        filter.ReportFilterItems.ForEach(
                            x =>
                                reportParameters.Add(x.Id.IsNumeric()
                                    ? new ReportParameter(filter.FilterName, x.Value,
                                        Convert.ToInt32(x.Id))
                                    : new ReportParameter(filter.FilterName, x.Id)));
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return reportParameters;
        }

        /// <summary>
        /// truncate temporary tables
        /// </summary>
        [Trace]
        private void TruncateTemporaryTables()
        {
            context.Database.ExecuteSqlCommand("DELETE FROM EMS_REPORT_XML_Params");
        }

        /// <summary>
        /// insert data into the xml parameter table
        /// </summary>
        /// <param name="code"></param>
        /// <param name="id"></param>
        /// <param name="value"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        [Trace]
        private void InsertXmlParams(string code, float? id, string value, DateTime? fromDate = null, DateTime? toDate = null)
        {
            //sql
            var sql = new StringBuilder();
            sql.AppendLine(
                "insert into EMS_REPORT_XML_Params(PARAMCODE, PARAMID, PARAMVALUE, PARAMFROMDATE, PARAMTODATE) ");
            sql.AppendLine("Values(:PARAMCODE, :PARAMID, :PARAMVALUE, :PARAMFROMDATE, :PARAMTODATE)");

            //parameters
            var paramCode = new OracleParameter("PARAMCODE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = code
            };
            var paramId = new OracleParameter("PARAMID", OracleDbType.Decimal, ParameterDirection.Input) { Value = id };
            var paramValue = new OracleParameter("PARAMVALUE", OracleDbType.Varchar2, ParameterDirection.Input)
            {
                Value = !string.IsNullOrEmpty(value) ? value : null
            };
            var paramFromDate = new OracleParameter("PARAMFROMDATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = fromDate
            };
            var paramToDate = new OracleParameter("PARAMTODATE", OracleDbType.Date, ParameterDirection.Input)
            {
                Value = toDate
            };

            //execute
            context.Database.ExecuteSqlCommand(sql.ToString(), paramCode, paramId, paramValue, paramFromDate, paramToDate);
        }

        /// <summary>
        /// save report parameters
        /// </summary>
        /// <param name="filterGraph"></param>
        /// <param name="trucateTempTables"></param>
        [Trace]
        private void SaveReportParameters(ReportFilterGraph filterGraph, bool trucateTempTables = true)
        {
            //open a transaction
            using (var trans = context.Database.BeginTransaction())
            {
                try
                {
                    //truncate temporary tables
                    if (trucateTempTables) TruncateTemporaryTables();

                    if (filterGraph.Filters.Any())
                    {
                        // get report Parameters
                        var reportParameters = GetReportParameters(filterGraph);

                        //iterate through repot parameters list and insert int the filter tables (global temporary tables)
                        foreach (var reportParameter in reportParameters)
                        {
                            InsertXmlParams(reportParameter.ParamCode, reportParameter.ParamId,
                                reportParameter.ParamValue, reportParameter.ParamFromDate,
                                reportParameter.ParamToDate);
                        }
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Unable to Save Filters within a transaction");
                    trans.Rollback();
                }
            }
        }

        /// <summary>
        /// build filter predicate for SP
        /// </summary>
        /// <param name="filters"></param>
        /// <param name="asOfDate"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        [Trace]
        private void BuildFilterPredicateForProc(Dictionary<string, List<string>> filters, DateTime asOfDate, int companyId, int userId)
        {
            var filterGraph = new ReportFilterGraph
            {
                Filters = new List<ReportFilter>()
            };

            var restrictionFilter = context.EMS_EQUITYHOLDER_FILTERS
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES)
               .Include(x => x.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES)
               .FirstOrDefault(x =>
                   x.COMPANYID == companyId &&
                   x.ISDELETED.ToUpper().Equals("N") &&
                   x.EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS.Any(y => y.USERID == userId)
                   );

            filterGraph.Filters.Add(new ReportFilter
            {
                FilterName = "USERID",
                FilterType = FilterType.Text,
                ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = userId.ToString() } }
            });

            if (restrictionFilter != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES != null && restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES.Count > 0)
            {
                var staticFields = context.EMS_EQUITYHOLDER_FILTER_FIELDS
                    .Where(x => x.ISDELETED == "N")
                    .Select(x => new { ID = x.ID, FIELDTYPE = x.FIELDTYPE, FIELDSOURCEID = x.FIELDSOURCEID, FIELDNAME = x.FIELDNAME }).ToList();

                var staticFieldValues = restrictionFilter.EMS_EQUITYHOLDER_FILTER_FIELD_VALUES
                    .GroupBy(x => x.FIELDID)
                    .Select(g => new
                    {
                        Key = g.Key,
                        Value = g.Select(v => v.FIELDVALUEID).ToList(),
                        Field = staticFields.First(x => x.ID == g.Key)
                    });

                var countries = context.BS__LOOKUP_VALUES.Where(a => a.LOOKUPCATEGORYID == 6 && a.COMPANYID == companyId)
                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE, Description = a.DESCRIPTION }).ToList();

                foreach (var fieldValue in staticFieldValues)
                {
                    var field = staticFields.FirstOrDefault(x => x.ID == fieldValue.Key && x.FIELDSOURCEID == 6);
                    if (field is null)
                    {
                        var filterName = fieldValue.Field.FIELDNAME.ToUpper();
                        if (filterName == "BRANCH/LOCATION")
                        {
                            filterName = "BRANCH";
                        }
                        else if (filterName == "EXPERIENCE GROUP")
                        {
                            filterName = "EXPERIENCEGROUP";
                        }
                        else if (filterName == "TAX ENTITY CODE")
                        {
                            filterName = "TAXENTITYID";
                        }

                        switch (fieldValue.Field.FIELDTYPE)
                        {
                            case "LKU":
                                var categories = context.BS__LOOKUP_VALUES.Where(a => a.COMPANYID == companyId && a.LOOKUPCATEGORYID == fieldValue.Field.FIELDSOURCEID && fieldValue.Value.Any(z => z == a.LOOKUPID))
                                    .Select(a => new { Key = (long)a.LOOKUPID, Value = a.VALUE }).ToList();

                                categories.ForEach(category =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = category.Value } }
                                    });
                                });
                                break;
                            case "TCE":
                                var taxEntityCodes = context.EMS_EQUITYHOLDER_TAX_ENTITIES.Where(a => fieldValue.Value.Any(z => z == a.TAXENTITYID))
                                    .Select(a => new { Value = a.TAXENTITYID }).ToList();

                                taxEntityCodes.ForEach(taxEntityCode =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = filterName,
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = taxEntityCode.Value.ToString() } }
                                    });
                                });
                                break;
                        }
                    }
                    else
                    {
                        var selectCountries = countries.Where(c => fieldValue.Value.Exists(v => v == c.Key)).Select(x => new { x.Description, x.Value }).ToList();
                        var countryCodes = selectCountries.Select(c => c.Value).ToList();

                        switch (field.FIELDNAME)
                        {
                            case "Home Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOMECOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Host Country":
                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "HOSTCOUNTRYLOOKUPID",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Work":
                                var locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "W")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "WORK",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                            case "Residence":
                                locations = context.EMS_EQUITYHOLDER_LOCATIONS.Where(a => a.EMS_EQUITYHOLDER.COMPANYID == companyId && countryCodes.Contains(a.COUNTRYCODE) && a.LOCATIONTYPECODE == "R")
                                    .Select(a => a.COUNTRYCODE).ToList();
                                selectCountries = countries.Where(c => locations.Exists(v => v == c.Value)).Select(x => new { x.Description, x.Value }).ToList();

                                selectCountries.ForEach(country =>
                                {
                                    filterGraph.Filters.Add(new ReportFilter
                                    {
                                        FilterName = "RESIDENCE",
                                        FilterType = FilterType.Text,
                                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = country.Description } }
                                    });
                                });
                                break;
                        }
                    }
                }
            }

            // status 
            if (filters.ContainsKey("status"))
            {
                List<string> acceptableItems = filters["status"].ToList();
                acceptableItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "STATUSCODE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("taxID"))
            {
                var searchItem = filters["taxID"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "TAXID",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("displayName") && filters["displayName"].Count > 0)
            {
                var searchItem = filters["displayName"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "DISPLAYNAME",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("payrollSiteId") && filters["payrollSiteId"].Count > 0)
            {
                var searchItem = filters["payrollSiteId"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PAYROLLSITEID",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("payrollLocation") && filters["payrollLocation"].Count > 0)
            {
                var searchItem = filters["payrollLocation"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PAYROLLLOCATION",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("searchEquityholder"))
            {
                var searchItem = filters["searchEquityholder"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "SEARCHEQUITYHOLDER",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }

            if (filters.ContainsKey("searchBy") && filters.ContainsKey("searchText"))
            {
                var searchBy = filters["searchBy"].FirstOrDefault();
                var searchText = filters["searchText"].FirstOrDefault();
                if (searchBy.Equals("equityHolderCode"))
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "EQUITYHOLDERCODE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchText } }
                    });
                }
                else if (searchBy.Equals("name"))
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "DISPLAYNAME",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchText } }
                    });
                }
            }
            if (filters.ContainsKey("firstName") && filters["firstName"].Count > 0)
            {
                var searchItem = filters["firstName"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "FIRSTNAME",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("middleName") && filters["middleName"].Count > 0)
            {
                var searchItem = filters["MIDDLENAME"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "MIDDLENAME",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("lastName") && filters["lastName"].Count > 0)
            {
                var searchItem = filters["lastName"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "LASTNAME",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCode") && filters["equityHolderCode"].Count > 0)
            {
                var searchItem = filters["equityHolderCode"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "EQUITYHOLDERCODE",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("ownerName") && filters["ownerName"].Count > 0)
            {
                var searchItem = filters["ownerName"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "OWNERNAME",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }

            if (filters.ContainsKey("nickName") && filters["nickName"].Count > 0)
            {
                var searchItem = filters["nickName"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "NICKNAME",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }

            if (filters.ContainsKey("referenceField") && filters["referenceField"].Count > 0)
            {
                var searchItem = filters["referenceField"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "REFERENCEFIELD",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }

            if (filters.ContainsKey("dateOfBirth") && filters["dateOfBirth"].Count == 2)
            {
                var startDate = filters["dateOfBirth"][0].ToDateTime();
                var endDate = filters["dateOfBirth"][1].ToDateTime();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "DATEOFBIRTH",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = startDate.ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = endDate.ToString("d")
                        }
                    }
                });
            }
            if (filters.ContainsKey("retirementEligibilityDate") && filters["retirementEligibilityDate"].Count == 2)
            {
                var startDate = filters["retirementEligibilityDate"][0].ToDateTime();
                var endDate = filters["retirementEligibilityDate"][1].ToDateTime();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "RETELIGIBILITYDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = startDate.ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = endDate.ToString("d")
                        }
                    }
                });
            }
            if (filters.ContainsKey("transferAgentAccountNumber") && filters["transferAgentAccountNumber"].Count > 0)
            {
                var searchItem = filters["transferAgentAccountNumber"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "TRANSFERAGENTACCOUNTNUMBER",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("comments") && filters["comments"].Count > 0)
            {
                var searchItem = filters["comments"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PARTICIPANTCOMMENT",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.suspendAwardVestUponTerm") && filters["equityHolderCompanyInfo.suspendAwardVestUponTerm"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.suspendAwardVestUponTerm"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "SUSPENDVESTUPONTERM",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("prohibitEsppLongShares") && filters["prohibitEsppLongShares"].Count == 1)
            {
                var searchItem = filters["prohibitEsppLongShares"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PROHIBITESPPLONGSHARES",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("prohibitOptionLongShares ") && filters["prohibitOptionLongShares "].Count == 1)
            {
                var searchItem = filters["prohibitOptionLongShares "].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PROHIBITOPTIONLONGSHARES",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("prohibitRsLongShares") && filters["prohibitRsLongShares"].Count == 1)
            {
                var searchItem = filters["prohibitRsLongShares"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PROHIBITRSLONGSHARES",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderInfo.securityHolderGroup") && filters["equityHolderInfo.securityHolderGroup"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.securityHolderGroup"].FirstOrDefault()?.ToLower();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "SECURITYHOLDERGROUP",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderInfo.securityHolderCategory") && filters["equityHolderInfo.securityHolderCategory"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.securityHolderCategory"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "SECURITYHOLDERCATEGORY",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderInfo.annualSalary") && filters["equityHolderInfo.annualSalary"].Count > 0)
            {
                var searchItem = filters["equityHolderInfo.annualSalary"].FirstOrDefault();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "ANNUALSALARY",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderInfo.compensationSource") && filters["equityHolderInfo.compensationSource"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.compensationSource"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "COMPENSATIONSOURCECOUNTRYCODE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderInfo.citizenship") && filters["equityHolderInfo.citizenship"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.citizenship"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "CITIZENSHIPCOUNTRYCODE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderInfo.exerciseTaxTreatment") && filters["equityHolderInfo.exerciseTaxTreatment"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.exerciseTaxTreatment"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "EXERCISETAXTREATMENTLOOKUPID",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderInfo.expatriateTaxStatus") && filters["equityHolderInfo.expatriateTaxStatus"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.expatriateTaxStatus"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "EXPATRIATETAXSTATUSLOOKUPID",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderInfo.homeCountry") && filters["equityHolderInfo.homeCountry"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.homeCountry"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "HOMECOUNTRYLOOKUPID",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderInfo.hostCountry") && filters["equityHolderInfo.hostCountry"].Count > 0)
            {
                var searchItems = filters["equityHolderInfo.hostCountry"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "HOSTCOUNTRYLOOKUPID",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.status") && filters["equityHolderCompanyInfo.status"].Count > 0)
            {
                var searchItems = new List<string>();
                filters["equityHolderCompanyInfo.status"].ForEach(item =>
                {
                    switch (item)
                    {
                        case "Terminated":
                            searchItems.Add("T");
                            break;
                        case "Active":
                            searchItems.Add("A");
                            break;
                        case "Transferred":
                            searchItems.Add("R");
                            break;
                        case "LeaveOfAbsence":
                            searchItems.Add("L");
                            break;
                        default:
                            searchItems.Add("A");
                            break;
                    }
                });

                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "STATUSCODE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.relationship") && filters["equityHolderCompanyInfo.relationship"].Count > 0)
            {
                var searchItems = new List<string>();
                filters["equityHolderCompanyInfo.relationship"].ForEach(item =>
                {
                    switch (item)
                    {
                        case "Employee":
                            searchItems.Add("E");
                            break;
                        case "Non-Employee":
                            searchItems.Add("N");
                            break;
                        case "Shareholder":
                            searchItems.Add("S");
                            break;
                        default:
                            searchItems.Add("E");
                            break;
                    }
                });

                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "RELATIONSHIPTOCOMPANYCODE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.title") && filters["equityHolderCompanyInfo.title"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.title"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "TITLE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.department") && filters["equityHolderCompanyInfo.department"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.department"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "DEPARTMENT",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.branch") && filters["equityHolderCompanyInfo.branch"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.branch"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "BRANCH",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.section") && filters["equityHolderCompanyInfo.section"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.section"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "SECTION",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.subsidiary") && filters["equityHolderCompanyInfo.subsidiary"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.subsidiary"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "SUBSIDIARY",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.experienceGroup") && filters["equityHolderCompanyInfo.experienceGroup"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.experienceGroup"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "EXPERIENCEGROUP",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.hireDate") && filters["equityHolderCompanyInfo.hireDate"].Count == 2)
            {
                var startDate = filters["equityHolderCompanyInfo.hireDate"][0].ToDateTime();
                var endDate = filters["equityHolderCompanyInfo.hireDate"][1].ToDateTime();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "HIREDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = startDate.ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = endDate.ToString("d")
                        }
                    }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.terminationDate") && filters["equityHolderCompanyInfo.terminationDate"].Count == 2)
            {
                var startDate = filters["equityHolderCompanyInfo.terminationDate"][0].ToDateTime();
                var endDate = filters["equityHolderCompanyInfo.terminationDate"][1].ToDateTime();
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "TERMINATIONDATE",
                    FilterType = FilterType.DateRange,
                    ReportFilterItems = new List<ReportFilterItem>
                    {
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = startDate.ToString("d")
                        },
                        new ReportFilterItem
                        {
                            Id = string.Empty,
                            Value = endDate.ToString("d")
                        }
                    }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.terminationType") && filters["equityHolderCompanyInfo.terminationType"].Count > 0)
            {
                var searchItems = filters["equityHolderCompanyInfo.terminationType"].ToList();
                searchItems.ForEach(searchItem =>
                {
                    filterGraph.Filters.Add(new ReportFilter
                    {
                        FilterName = "TERMINATIONTYPE",
                        FilterType = FilterType.Text,
                        ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                    });
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isBlackoutInsider") && filters["equityHolderCompanyInfo.isBlackoutInsider"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isBlackoutInsider"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "INSIDER",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isSection16Insider") && filters["equityHolderCompanyInfo.isSection16Insider"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isSection16Insider"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "SECTION16INSIDER",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderInfo.is10b51") && filters["equityHolderInfo.is10b51"].Count == 1)
            {
                var searchItem = filters["equityHolderInfo.is10b51"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "IS10b51",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("preClearanceRequired") && filters["preClearanceRequired"].Count == 1)
            {
                var searchItem = filters["preClearanceRequired"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "PRECLEARANCE",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isOfficer") && filters["equityHolderCompanyInfo.isOfficer"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isOfficer"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "OFFICERFLAG",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isNamedExecutive") && filters["equityHolderCompanyInfo.isNamedExecutive"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isNamedExecutive"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "NAMEDEXECUTIVE",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isOver10PercentOwner") && filters["equityHolderCompanyInfo.isOver10PercentOwner"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isOver10PercentOwner"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "10.5" : "0";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "OWNERSHIPPERCENT",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }
            if (filters.ContainsKey("equityHolderCompanyInfo.isDirector") && filters["equityHolderCompanyInfo.isDirector"].Count == 1)
            {
                var searchItem = filters["equityHolderCompanyInfo.isDirector"].FirstOrDefault();
                searchItem = searchItem == "Yes" ? "Y" : "N";
                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "DIRECTOR",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem> { new ReportFilterItem { Value = searchItem } }
                });
            }

            if (filters.ContainsKey("validBrokerageAccount") && filters["validBrokerageAccount"].Count == 1)
            {
                var filterValue = filters["validBrokerageAccount"].FirstOrDefault();
                var searchItem = string.IsNullOrWhiteSpace(filterValue)
                    ? 0
                    : filterValue.Equals("Yes", StringComparison.OrdinalIgnoreCase) ? 1 : 0;

                filterGraph.Filters.Add(new ReportFilter
                {
                    FilterName = "VALIDBROKERAGEACCOUNT",
                    FilterType = FilterType.Text,
                    ReportFilterItems = new List<ReportFilterItem>
                                                                {
                                                                    new ReportFilterItem {Value = searchItem.ToString()}
                                                                }
                });
            }

            SaveReportParameters(filterGraph);
        }

        [Trace]
        public ParticipantAdvisor GetParticipantAdvisor(int equityHolderId, int companyId)
        {
            ParticipantAdvisor participantAdvisor = null;

            if (Exists(equityHolderId, companyId))
            {
                var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                if (brokerId.HasValue)
                {
                    var entity = context.EMS_PARTICIPANT_ADVISORS.SingleOrDefault(x => x.BROKERID == brokerId.Value && x.EQUITYHOLDERID == equityHolderId);
                    if (entity != null)
                    {
                        var accountNumber = context.Database.SqlQuery<string>(
                                "select decrypt(accountnumber) from ems_participant_advisor where participantadvisorid = :PARTICIPANTADVISORID",
                                entity.PARTICIPANTADVISORID).FirstOrDefault();
                        participantAdvisor = new ParticipantAdvisor()
                        {
                            AccountActive = string.IsNullOrWhiteSpace(entity.ACCOUNTACTIVEFLAG) ? false
                                : entity.ACCOUNTACTIVEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                            AccountAssociationCode = entity.ACCOUNTASSOCIATIONCODE,
                            AccountNumber = accountNumber,
                            AccountTypeCode = entity.ACCOUNTTYPECODE,
                            AdvisorId = entity.ADVISORID?.ToInt(),
                            BrokerId = entity.BROKERID.ToInt(),
                            EquityHolderId = entity.EQUITYHOLDERID.ToInt(),
                            Id = entity.PARTICIPANTADVISORID.ToInt(),
                            OnlineTradingAgreementOnFile = string.IsNullOrWhiteSpace(entity.ONLINETRADINGAGREEMENTONFILE) ? false
                                : entity.ONLINETRADINGAGREEMENTONFILE.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                            SloaOnFile = string.IsNullOrWhiteSpace(entity.SLOAONFILEFLAG) ? false
                                : entity.SLOAONFILEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                            W8OnFile = string.IsNullOrWhiteSpace(entity.W8ONFILEFLAG) ? false
                                : entity.W8ONFILEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                            W9OnFile = string.IsNullOrWhiteSpace(entity.W9ONFILEFLAG) ? false
                                : entity.W9ONFILEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase)
                        };
                    }
                }
            }

            return participantAdvisor;
        }

        [Trace]
        public ISaveResult CreateParticipantAdvisor(ParticipantAdvisor participantAdvisor, int userId)
        {
            if (participantAdvisor == null)
            {
                throw new ArgumentNullException(nameof(participantAdvisor));
            }
            var result = new SaveResult();
            try
            {
                result = PersistParticipantAdvisor(participantAdvisor, userId, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save participant advisor");
                result.Errors.Add("Database error during save operation.");
            }
            return result;
        }

        [Trace]
        public ISaveResult CreateAdvisor(ParticipantAdvisor participantAdvisor, int userId)
        {
            if (participantAdvisor == null)
            {
                throw new ArgumentNullException(nameof(participantAdvisor));
            }
            var result = new SaveResult();
            try
            {
                result = PersistAdvisor(participantAdvisor, userId, true);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save participant advisor");
                result.Errors.Add("Database error during save operation.");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateParticipantAdvisor(ParticipantAdvisor participantAdvisor, int userId)
        {
            if (participantAdvisor == null)
            {
                throw new ArgumentNullException(nameof(participantAdvisor));
            }
            var result = new SaveResult();
            try
            {
                result = PersistParticipantAdvisor(participantAdvisor, userId, false);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save participant advisor");
                result.Errors.Add("Database error during save operation.");
            }
            return result;
        }

        [Trace]
        public ISaveResult UpdateAdvisor(ParticipantAdvisor participantAdvisor, int userId)
        {
            if (participantAdvisor == null)
            {
                throw new ArgumentNullException(nameof(participantAdvisor));
            }
            var result = new SaveResult();
            try
            {
                result = PersistAdvisor(participantAdvisor, userId, false);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save participant advisor");
                result.Errors.Add("Database error during save operation.");
            }
            return result;
        }

        [Trace]
        private SaveResult PersistParticipantAdvisor(ParticipantAdvisor participantAdvisor, int userId, bool createNew)
        {
            if (participantAdvisor == null)
            {
                throw new ArgumentNullException(nameof(participantAdvisor));
            }
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                EMS_PARTICIPANT_ADVISOR entity;
                if (createNew)
                {
                    entity = new EMS_PARTICIPANT_ADVISOR();
                    entity.PARTICIPANTADVISORID = context.Database.SqlQuery<long>("select seq_ems_participant_advisor_id.nextval from dual").FirstOrDefault();

                    // make sure no duplicate unique constraint (broker ID, equity holder ID) exists
                    if (context.EMS_PARTICIPANT_ADVISORS.Any(x => x.BROKERID == participantAdvisor.BrokerId
                        && x.EQUITYHOLDERID == participantAdvisor.EquityHolderId))
                    {
                        result.AddError("Duplicate broker ID & equity holder ID combination. This combination must be unique.");
                        return result;
                    }
                }
                else
                {
                    entity = context.EMS_PARTICIPANT_ADVISORS.FirstOrDefault(x => x.PARTICIPANTADVISORID == participantAdvisor.Id);
                    if (entity == null)
                    {
                        result.AddError("Cannot find participant advisor record");
                        return result;
                    }
                }

                participantAdvisor.Id = entity.PARTICIPANTADVISORID.ToInt();
                entity.ACCOUNTACTIVEFLAG = participantAdvisor.AccountActive ? "Y" : "N";
                entity.ACCOUNTASSOCIATIONCODE = participantAdvisor.AccountAssociationCode ?? "X";
                entity.ACCOUNTTYPECODE = participantAdvisor.AccountTypeCode ?? "X";
                if (participantAdvisor.AdvisorId.HasValue && participantAdvisor.AdvisorId.Value > 0)
                {
                    entity.ADVISORID = participantAdvisor.AdvisorId.Value;
                }
                entity.BROKERID = participantAdvisor.BrokerId;
                entity.EQUITYHOLDERID = participantAdvisor.EquityHolderId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.ONLINETRADINGAGREEMENTONFILE = participantAdvisor.OnlineTradingAgreementOnFile ? "Y" : "N";
                entity.SLOAONFILEFLAG = participantAdvisor.SloaOnFile ? "Y" : "N";
                entity.W8ONFILEFLAG = participantAdvisor.W8OnFile ? "Y" : "N";
                entity.W9ONFILEFLAG = participantAdvisor.W9OnFile ? "Y" : "N";
                if (createNew)
                {
                    // save the initial record so we have an ID to work with
                    try
                    {
                        context.EMS_PARTICIPANT_ADVISORS.Add(entity);
                        result.RecordsChanged += context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save participant advisor");
                        result.Errors.Add("Database error during save operation.");
                        trans.Rollback();
                        return result;
                    }
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();

                    // update the account number now that we are sure the record exists in the database
                    context.Database.ExecuteSqlCommand("update ems_participant_advisor set accountnumber = crypt(:ACCOUNTNUMBER) where participantadvisorid = :ID", participantAdvisor.AccountNumber, participantAdvisor.Id);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save participant advisor");
                    result.Errors.Add("Database error during save operation.");
                    trans.Rollback();
                }
            }

            return result;
        }


        [Trace]
        public ParticipantAdvisor GetAdvisor(int equityHolderId, int companyId, int roleId)
        {
            ParticipantAdvisor participantAdvisor = null;

            if (roleId == (int)RoleEnum.NewAdvisor)
            {
                if (Exists(equityHolderId, companyId))
                {
                    var brokerRelation = _brokerRepository.GetBrokerRelation(companyId);
                    var brokerId = brokerRelation.DefaultBrokerId ?? brokerRelation.FixBrokerId;
                    if (brokerId.HasValue)
                    {
                        var entity = context.EMS_PARTICIPANT_ADVISORS.SingleOrDefault(x => x.BROKERID == brokerId.Value && x.EQUITYHOLDERID == equityHolderId);
                        if (entity != null)
                        {
                            var accountNumber = context.Database.SqlQuery<string>(
                                    "select decrypt(accountnumber) from ems_participant_advisor where participantadvisorid = :PARTICIPANTADVISORID",
                                    entity.PARTICIPANTADVISORID).FirstOrDefault();
                            var defFixBroker = context.Database.SqlQuery<string>(
                                "select nvl(case when c.companydedicatedfixbroker=brokerId then 'Yes' else 'No' end,'No') DedFIXBroker from bs__ems_company c where c.companyid = companyId"
                                ).FirstOrDefault();

                            participantAdvisor = new ParticipantAdvisor()
                            {
                                AccountActive = string.IsNullOrWhiteSpace(entity.ACCOUNTACTIVEFLAG) ? false
                                    : entity.ACCOUNTACTIVEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                                AccountAssociationCode = entity.ACCOUNTASSOCIATIONCODE,
                                AccountNumber = accountNumber,
                                AccountTypeCode = entity.ACCOUNTTYPECODE,
                                AdvisorId = entity.ADVISORID?.ToInt(),
                                BrokerId = entity.BROKERID.ToInt(),
                                EquityHolderId = entity.EQUITYHOLDERID.ToInt(),
                                Id = entity.PARTICIPANTADVISORID.ToInt(),
                                OnlineTradingAgreementOnFile = string.IsNullOrWhiteSpace(entity.ONLINETRADINGAGREEMENTONFILE) ? false
                                    : entity.ONLINETRADINGAGREEMENTONFILE.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                                SloaOnFile = string.IsNullOrWhiteSpace(entity.SLOAONFILEFLAG) ? false
                                    : entity.SLOAONFILEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                                W8OnFile = string.IsNullOrWhiteSpace(entity.W8ONFILEFLAG) ? false
                                    : entity.W8ONFILEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                                W9OnFile = string.IsNullOrWhiteSpace(entity.W9ONFILEFLAG) ? false
                                    : entity.W9ONFILEFLAG.Trim().ToUpper().Equals("Y", StringComparison.InvariantCultureIgnoreCase),
                                DateOpened = entity.DATEOPENED?.Date,
                                DateClosed = entity.DATECLOSED?.Date,
                                WireRoutingNumber = entity.WIREROUTINGNUMBER?.ToString(),
                                DefaultFixBroker = defFixBroker
                            };
                        }
                    }
                }

            }
            else
            {
                throw new System.InvalidOperationException("New Advisor can only query Brokerage Information");
            }

            return participantAdvisor;
        }

        [Trace]
        private SaveResult PersistAdvisor(ParticipantAdvisor participantAdvisor, int userId, bool createNew)
        {
            if (participantAdvisor == null)
            {
                throw new ArgumentNullException(nameof(participantAdvisor));
            }
            var result = new SaveResult();

            using (var trans = context.Database.BeginTransaction())
            {
                EMS_PARTICIPANT_ADVISOR entity;
                if (createNew)
                {
                    entity = new EMS_PARTICIPANT_ADVISOR();
                    entity.PARTICIPANTADVISORID = context.Database.SqlQuery<long>("select seq_ems_participant_advisor_id.nextval from dual").FirstOrDefault();

                    // make sure no duplicate unique constraint (broker ID, equity holder ID) exists
                    if (context
                        .EMS_PARTICIPANT_ADVISORS.Any(x => x.BROKERID == participantAdvisor.BrokerId
                        && x.EQUITYHOLDERID == participantAdvisor.EquityHolderId))
                    {
                        result.AddError("Duplicate broker ID & equity holder ID combination. This combination must be unique.");
                        return result;
                    }
                }
                else
                {
                    entity = context.EMS_PARTICIPANT_ADVISORS.FirstOrDefault(x => x.PARTICIPANTADVISORID == participantAdvisor.Id);
                    if (entity == null)
                    {
                        result.AddError("Cannot find participant advisor record");
                        return result;
                    }
                }

                participantAdvisor.Id = entity.PARTICIPANTADVISORID.ToInt();
                entity.ACCOUNTACTIVEFLAG = participantAdvisor.AccountActive ? "Y" : "N";
                entity.ACCOUNTASSOCIATIONCODE = participantAdvisor.AccountAssociationCode;
                entity.ACCOUNTTYPECODE = participantAdvisor.AccountTypeCode;
                if (participantAdvisor.AdvisorId.HasValue && participantAdvisor.AdvisorId.Value > 0)
                {
                    entity.ADVISORID = participantAdvisor.AdvisorId.Value;
                }
                entity.BROKERID = participantAdvisor.BrokerId;
                entity.EQUITYHOLDERID = participantAdvisor.EquityHolderId;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.ONLINETRADINGAGREEMENTONFILE = participantAdvisor.OnlineTradingAgreementOnFile ? "Y" : "N";
                entity.SLOAONFILEFLAG = participantAdvisor.SloaOnFile ? "Y" : "N";
                entity.W8ONFILEFLAG = participantAdvisor.W8OnFile ? "Y" : "N";
                entity.W9ONFILEFLAG = participantAdvisor.W9OnFile ? "Y" : "N";
                entity.DATECLOSED = participantAdvisor.DateClosed;
                entity.DATEOPENED = participantAdvisor.DateOpened;
                entity.WIREROUTINGNUMBER = participantAdvisor.WireRoutingNumber;
                if (entity.EMS_EQUITYHOLDER != null)
                    entity.EMS_EQUITYHOLDER.ACCACTIVATIONSETTING = participantAdvisor.AccActivationSetting;
                else
                {
                    entity.EMS_EQUITYHOLDER = context.EMS_EQUITYHOLDERS.FirstOrDefault(x => x.EQUITYHOLDERID == participantAdvisor.EquityHolderId);
                    entity.EMS_EQUITYHOLDER.ACCACTIVATIONSETTING = participantAdvisor.AccActivationSetting;
                }

                if (createNew)
                {
                    // save the initial record so we have an ID to work with
                    try
                    {
                        context.EMS_PARTICIPANT_ADVISORS.Add(entity);
                        result.RecordsChanged += context.SaveChanges();
                        result.CreatedIds.Add(participantAdvisor.Id);
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "Failed to save participant advisor");
                        result.Errors.Add("Database error during save operation.");
                        trans.Rollback();
                        return result;
                    }
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();

                    // update the account number now that we are sure the record exists in the database
                    context.Database.ExecuteSqlCommand("update ems_participant_advisor set accountnumber = crypt(:ACCOUNTNUMBER) where participantadvisorid = :ID", participantAdvisor.AccountNumber, participantAdvisor.Id);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Failed to save participant advisor");
                    result.Errors.Add("Database error during save operation.");
                    trans.Rollback();
                }
            }

            return result;
        }

        [Trace]
        public int? GetEquityHolderByAccountNumber(string accountNumber, int brokerId)
        {
            if (string.IsNullOrWhiteSpace(accountNumber)) return null;

            var equityHolderIds = context.Database.SqlQuery<decimal>(
                @"select equityholderid
                    from ems_participant_advisor
                   where brokerid = :BROKERID
                     and decrypt(accountnumber) = :ACCOUNTNUMBER", brokerId, accountNumber).ToList();

            if (!equityHolderIds.Any()) return null;

            if (equityHolderIds.Count > 1)
            {
                Log.Error("Equity holder account number collision (Broker ID: {BrokerId}, Equity Holder IDs: {EquityHolderIds}).", brokerId, string.Join(", ", equityHolderIds));
                return null;
            }
            return equityHolderIds[0].ToInt();
        }

        [Trace]
        public string GetTickerSymbolByEquityHolderId(int equityHolderId)
        {
            string tickerSymbol = (from equityHolder in context.EMS_EQUITYHOLDERS
                                   join company in context.BS__EMS_COMPANIES on equityHolder.COMPANYID equals company.COMPANYID
                                   where equityHolder.EQUITYHOLDERID == equityHolderId
                                   select company.TICKERSYMBOL).FirstOrDefault();

            return tickerSymbol;
        }

        [Trace]
        public string GetEquityHolderCell(int equityHolderId, DateTime now)
        {
            return context.EMS_EQUITYHOLDERS.Where(eqh => eqh.EQUITYHOLDERID == equityHolderId)
                .SelectMany(eqh => eqh.EMS_EQUITYHOLDER_LOCATION
                    .Where(l => l.ASOFDATE == context.EMS_EQUITYHOLDER_LOCATIONS
                        .Where(l2 => l2.EQUITYHOLDERID == equityHolderId && l2.ASOFDATE < DateTime.Now)
                        .Max(l2 => l2.ASOFDATE)))
                .OrderByDescending(l => l.ASOFDATE)
                .Select(l => l.CELLPHONE)
                .FirstOrDefault();
        }

        [Trace]
        public List<TaxDistributionEntry> GetTaxDistributions(int equityHolderId, int companyId)
        {
            // Check the feature flag
            if (!_featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId).Enabled)
            {
                return new List<TaxDistributionEntry>();
            }

            IQueryable<EMS_EQH_TAX_DISTRIBUTION> qEntities = context.EMS_EQH_TAX_DISTRIBUTIONS
                .Where(d => d.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId)
                .Where(d => d.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .OrderBy(d => d.DISTRIBUTIONDATE)
                .ThenBy(d => d.LASTMODDATETIME);

            var entities = qEntities
                .Select(d => new TaxDistributionEntry()
                {
                    Id = d.ID,
                    DistributionAmount = d.DISTRIBUTIONAMOUNT,
                    DistributionDate = d.DISTRIBUTIONDATE
                })
                .ToList();

            return entities;
        }

        [Trace]
        public ISaveResult CreateTaxDistribution(int equityHolderId, int companyId, TaxDistributionEntry newTaxDist, int userId)
        {
            var saveResult = new SaveResult();

            // Check the feature flag
            if (!_featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId).Enabled)
            {
                saveResult.AddError("Profit interest features are not enabled");
                return saveResult;
            }

            // Validation
            bool duplicateDist = context.EMS_EQH_TAX_DISTRIBUTIONS
                .Where(d => d.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId)
                .Where(d => d.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .Where(d => d.DISTRIBUTIONAMOUNT == newTaxDist.DistributionAmount)
                .Where(d => d.DISTRIBUTIONDATE == newTaxDist.DistributionDate)
                .Any();

            if (duplicateDist)
            {
                saveResult.Errors.Add("A distribution with this date and amount already exists");
                return saveResult;
            }

            try
            {
                // Generate a new PK
                ISequence seq = context.GetSequence("SEQ_EMS_EQH_TAX_DIST");
                decimal primaryKey = seq.GetNextVal();

                // Populate a new entity
                EMS_EQH_TAX_DISTRIBUTION newTaxDistEntity = new EMS_EQH_TAX_DISTRIBUTION()
                {
                    ID = primaryKey,
                    DISTRIBUTIONAMOUNT = newTaxDist.DistributionAmount,
                    DISTRIBUTIONDATE = newTaxDist.DistributionDate,
                    EQUITYHOLDERID = equityHolderId,
                    LASTMODDATETIME = DateTime.Now,
                    LASTMODUSERID = userId
                };

                // Save
                context.EMS_EQH_TAX_DISTRIBUTIONS.Add(newTaxDistEntity);
                context.SaveChanges();

                saveResult.CreatedIds.Add(primaryKey.ToInt());
                saveResult.RecordsChanged = 1;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save new tax distribution for equity holder {EquityHolderId}", equityHolderId);
                saveResult.Errors.Add("Database error during save operation.");
#if DEBUG
                saveResult.Errors.Add(ex.Message);
#endif
            }

            return saveResult;
        }
        [Trace]
        private void UpdateRetirementEligibilityDatetoAllGrants(int equityHolderId, int companyId, DateTime retirementEligibilityDate)
        {
            try
            {
                //if one participant having more than 1000 grants/rewards, entity framework code taking more than 50 seconds.So followed another approach i.e  exeute command for bulk  retirement update.
                var p1 = new OracleParameter("retirementEligibilityDate", retirementEligibilityDate);
                var p2 = new OracleParameter("equityHolderId", equityHolderId);
                var p3 = new OracleParameter("companyId", companyId);
                var parameters = new object[] { p1, p2, p3 };
                context.Database.ExecuteSqlCommand("UPDATE BS__EMS_OPTION_GRANT SET RETELIGIBILITYDATE = :retirementEligibilityDate WHERE EQUITYHOLDERID = :equityHolderId and COMPANYID=:companyId and RETELIGIBILITYDATE IS NULL", parameters);
                context.Database.ExecuteSqlCommand("UPDATE EMS_RS_AWARD SET RETELIGIBILITYDATE = :retirementEligibilityDate WHERE EQUITYHOLDERID = :equityHolderId and COMPANYID=:companyId and RETELIGIBILITYDATE IS NULL", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update participant retirement eligibility date  as all grants retirement eligibility date for equity holder {EquityHolderId}", equityHolderId);
            }
        }
        [Trace]
        private void UpdateTaxationREdatetoAwards(int equityHolderId, int companyId, DateTime txretirementEligibilityDate)
        {
            try
            {
                var p1 = new OracleParameter("retirementEligibilityDate", txretirementEligibilityDate.Date);
                var p2 = new OracleParameter("equityHolderId", equityHolderId);
                var p3 = new OracleParameter("companyId", companyId);
                var p4 = new OracleParameter("taxretirementEligibility", "Y");
                var parameters = new object[] { p1, p2, p3, p4 };
                context.Database.ExecuteSqlCommand("UPDATE EMS_RS_AWARD SET TAXATIONREDATE = :retirementEligibilityDate WHERE EQUITYHOLDERID = :equityHolderId and COMPANYID=:companyId and  TAXATIONREDATE IS NULL and TAXATIONRETIREMENTELIGIBLE= :taxretirementEligibility", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update participant TAXATIONREDATE  as applicable grants retirement eligibility date for equity holder {EquityHolderId}", equityHolderId);
            }
        }
        [Trace]
        public ISaveResult UpdateTaxDistribution(int equityHolderId, int companyId, TaxDistributionEntry updatedTaxDist, int userID)
        {
            var saveResult = new SaveResult();

            // Check the feature flag
            if (!_featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId).Enabled)
            {
                saveResult.AddError("Profit interest features are not enabled");
                return saveResult;
            }

            // Validation
            bool duplicateDist = context.EMS_EQH_TAX_DISTRIBUTIONS
                .Where(d => d.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId)
                .Where(d => d.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .Where(d => d.DISTRIBUTIONAMOUNT == updatedTaxDist.DistributionAmount)
                .Where(d => d.DISTRIBUTIONDATE == updatedTaxDist.DistributionDate)
                .Where(d => d.ID != updatedTaxDist.Id)
                .Any();

            if (duplicateDist)
            {
                saveResult.Errors.Add("A distribution with this date and amount already exists");
                return saveResult;
            }

            EMS_EQH_TAX_DISTRIBUTION targetEntity = context.EMS_EQH_TAX_DISTRIBUTIONS
                .Where(d => d.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId)
                .Where(d => d.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .Where(d => d.ID == updatedTaxDist.Id)
                .SingleOrDefault();

            if (targetEntity == null)
            {
                saveResult.AddError("Tax distribution record no longer exists");
                return saveResult;
            }

            try
            {
                // Update the entity
                targetEntity.DISTRIBUTIONDATE = updatedTaxDist.DistributionDate;
                targetEntity.DISTRIBUTIONAMOUNT = updatedTaxDist.DistributionAmount;
                targetEntity.LASTMODDATETIME = DateTime.Now;
                targetEntity.LASTMODUSERID = userID;

                context.SaveChanges();
                saveResult.RecordsChanged = 1;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to update tax distribution for equity holder {EquityHolderId}", equityHolderId);
                saveResult.Errors.Add("Database error during save operation.");
#if DEBUG
                saveResult.Errors.Add(ex.Message);
#endif
            }

            return saveResult;
        }

        [Trace]
        public ISaveResult DeleteTaxDistributions(int equityHolderId, int companyId, ICollection<decimal> distributionsIds)
        {
            var saveResult = new SaveResult();

            // Check the feature flag
            if (!_featureRepo.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, companyId).Enabled)
            {
                saveResult.AddError("Profit interest features are not enabled");
                return saveResult;
            }

            List<EMS_EQH_TAX_DISTRIBUTION> distributionsToDelete = context.EMS_EQH_TAX_DISTRIBUTIONS
                .AsExpandable()
                .Where(d => d.EMS_EQUITYHOLDER.EQUITYHOLDERID == equityHolderId)
                .Where(d => d.EMS_EQUITYHOLDER.COMPANYID == companyId)
                .Where(d => distributionsIds.Contains(d.ID))
                .ToList();

            try
            {
                context.EMS_EQH_TAX_DISTRIBUTIONS.RemoveRange(distributionsToDelete);
                context.SaveChanges();

                saveResult.RecordsChanged = distributionsToDelete.Count;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to delete tax distributions for equity holder {EquityHolderId}", equityHolderId);
                saveResult.Errors.Add("Database error during delete operation.");
#if DEBUG
                saveResult.Errors.Add(ex.Message);
#endif
            }

            return saveResult;
        }

        public ISaveResult UpdateLongSharesData(ParticipantLongSharesData participantLongSharesData, int equityHolderId, int companyId, int userId)
        {
            var saveResult = new SaveResult();

            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);

            var entity = context.EMS_EQUITYHOLDERS.AsExpandable().Where(predicate).FirstOrDefault();
            if (entity == null)
            {
                saveResult.Errors.Add("Could not find equity holder to update the long shares information.");
                return saveResult;
            }

            try
            {
                entity.PROHIBITESPPLONGSHARES = participantLongSharesData.ProhibitEsppLongShares ? "Y" : "N";
                entity.PROHIBITOPTIONLONGSHARES = participantLongSharesData.ProhibitOptionLongShares ? "Y" : "N";
                entity.PROHIBITRSLONGSHARES = participantLongSharesData.ProhibitRsLongShares ? "Y" : "N";

                entity.LASTMODUSERID = userId;
                entity.LASTMODDATETIME = DateTime.Now;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to udpate long shares information for equity holder {EquityHolderId}", equityHolderId);
                saveResult.Errors.Add("Could not change long shares information.");
#if DEBUG
                saveResult.Errors.Add(ex.Message);
#endif
            }

            return saveResult;
        }
    }
}