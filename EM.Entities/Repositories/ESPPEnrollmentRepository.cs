using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Common;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Extensions;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using LinqKit;
using Datadog.Trace.Annotations;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories
{
    public class ESPPEnrollmentRepository : SessionInfoRepository, IESPPEnrollmentRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<ESPPEnrollmentRepository>();
        private readonly IOracleFunctions oracleFunctions;
        private readonly IEquityHolderQueryFactory equityHolderQueryFactory;
        private readonly IFeatureRepository _featureRepo;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;

        public ESPPEnrollmentRepository(
            IOracleContext databaseContext,
            IOracleFunctions oracleFunctions,
            IEquityHolderQueryFactory equityHolderQueryFactory,
            IFeatureRepository featureRepo,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository)
            : base(databaseContext)
        {
            this.oracleFunctions = oracleFunctions;
            this.equityHolderQueryFactory = equityHolderQueryFactory;
            this._featureRepo = featureRepo;
            this._fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;

        }

        [Trace]
        public Tuple<int, List<ESPPEnrollmentList>> GetESPPEnrollmentList(
            int companyId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters = null,
            string sortColumn = null,
            bool sortDescending = false)
        {
            var payrollLocationKeyId = GetConnectorKeyId("PAYROLL LOCATION");
            var payrollSiteKeyId = GetConnectorKeyId("PAYROLL SITE ID");

            // build queries
            var query = GetESPPEnrollmentListQuery(companyId, payrollLocationKeyId, payrollSiteKeyId);
            var filterQuery = GetESPPEnrollmentListFilterQuery(query, filters);
            var orderedQuery = GetESPPEnrollmentListSortQuery(filterQuery, sortColumn, sortDescending);
            var pageQuery = orderedQuery.Skip(pageSize * (page - 1)).Take(pageSize);

            // execute database requests
            var total = filterQuery.Count();
            var list = pageQuery.ToList();

            return Tuple.Create(total, list);
        }

        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        [Trace]
        private decimal? GetConnectorKeyId(string keyName)
        {
            return context.EMS_CONNECTOR_KEYS
                .FirstOrDefault(x => x.EMS_CONNECTOR_KEYNAME.KEYNAME == keyName)
                ?.CONNECTORKEYID;
        }

        [Trace]
        private IQueryable<ESPPEnrollmentList> GetESPPEnrollmentListQuery(int companyId, decimal? payrollLocationKeyId, decimal? payrollSiteKeyId)
        {
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            bool isMultiCurrencyEnabled = _featureRepo.IsMulticurrencyEnabled(companyId);

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
            }

            var enrollmentStatusQuery = GetEnrollmentStatusQuery();
            var enrollmentTypeQuery = GetEnrollmentTypeQuery();
            var nameQuery = equityHolderQueryFactory.DisplayNameSelector();
            var payrollAmountQuery = GetPayrollAmountQuery();
            var payrollElectionCurrency = GetElectionCurrencyQuery();
            var payrollLocationQuery = GetConnectorEquityHolderPropQuery(payrollLocationKeyId);
            var payrollSiteIdQuery = GetConnectorEquityHolderPropQuery(payrollSiteKeyId);
            var terminationDateQuery = GetTerminationDateQuery();

            var query = context.ESPP_EMPLOYEE_ENROLLMENTS
                .Where(predicate)
                .Where(x => x.ESPP_OFFERING_PERIOD.COMPANYID == companyId)
                .LeftJoin(context.ESPP_PAYROLL_ELECTION_HISTORY, en => en.ENROLLMENTID, ele => ele.ENROLLMENTID, (en, ele) => new { en, ele })
                .LeftJoin(context.ESPP_ENROLLMENT_PERIODS, x => x.ele.ENROLLMENTPERIODID.Value, ep => ep.ENROLLMENTPERIODID, (x, ep) => new { x.en, x.ele, ep })
                .LeftJoin(context.ESPP_PURCHASE_PERIODS, x => x.ep.PURCHASEPERIODID ?? x.en.PURCHASEPERIODID, pp => pp.PURCHASEPERIODID, (x, pp) => new { x.en, x.ele, x.ep, pp })
                .LeftJoin(context.ESPP_OFFERING_PERIODS, x => x.en.ROLLFWDTOOP, rop => rop.OFFERINGPERIODID, (x, rop) => new { x.en, x.ele, x.ep, x.pp, rop })
                .LeftJoin(context.ESPP_PAYROLL_ELECTIONS, x => x.ele == null ? x.en.ENROLLMENTID : (decimal?)null, pe => pe.ENROLLMENTID, (x, pe) => new { x.en, x.ele, x.ep, x.pp, x.rop, pe })
                .AsExpandable()
                .Select(x => new ESPPEnrollmentList()
                {
                    ElectionDate = (DateTime)DbFunctions.TruncateTime((DateTime?)x.ele.ASOFDATE ?? x.pe.ASOFDATE),
                    EnrollmentId = (int)x.en.ENROLLMENTID,
                    EnrollmentStatus = enrollmentStatusQuery.Invoke(x.ele, x.en.ESPP_OFFERING_PERIOD, x.en, x.rop),
                    EnrollmentType = enrollmentTypeQuery.Invoke(x.ele),
                    Equityholdercode = x.en.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    LastModDateTime = x.ele.LASTMODDATETIME ?? x.pe.LASTMODDATETIME,
                    Name = nameQuery.Invoke(x.en.EMS_EQUITYHOLDER),
                    OfferingPeriodID = (int)x.en.OFFERINGPERIODID,
                    OpBeginDate = DbFunctions.TruncateTime(x.en.ESPP_OFFERING_PERIOD.OFFERINGBEGINDATE),
                    OpEndDate = DbFunctions.TruncateTime(x.en.ESPP_OFFERING_PERIOD.OFFERINGENDDATE),
                    OpName = x.en.ESPP_OFFERING_PERIOD.OFFERINGPERIODNUM,
                    PayrollAmount = payrollAmountQuery.Invoke(x.ele.PERCENTORDOLLAR ?? x.pe.PERCENTORDOLLAR, x.ele.ELECTIONAMT ?? x.pe.ELECTIONAMT.Value, isMultiCurrencyEnabled),
                    PayrollCurrency = payrollElectionCurrency.Invoke(x.ele.PERCENTORDOLLAR ?? x.pe.PERCENTORDOLLAR, x.ele.ENROLLMENTCURRENCY ?? x.pe.ENROLLMENTCURRENCY, isMultiCurrencyEnabled),
                    PayrollLocation = payrollLocationQuery.Invoke(x.en.EMS_EQUITYHOLDER),
                    PayrollSiteId = payrollSiteIdQuery.Invoke(x.en.EMS_EQUITYHOLDER),
                    PlanName = x.en.ESPP_OFFERING_PERIOD.ESPP_PLAN.ESPPPLANNAME,
                    PpBeginDate = DbFunctions.TruncateTime(x.pp.PERIODBEGINDATE),
                    PpEndDate = DbFunctions.TruncateTime(x.pp.PERIODENDDATE),
                    PpName = F_TO_CHAR.Invoke(x.pp.PURCHASEPERIODNUM.Value, null),
                    TerminationDate = terminationDateQuery.Invoke(x.en.EMS_EQUITYHOLDER, (DateTime?)x.ele.ASOFDATE ?? x.pe.ASOFDATE),
                });

            return query;
        }

        [Trace]
        private Expression<Func<ESPP_PAYROLL_ELECTION_HISTORY, ESPP_OFFERING_PERIOD, ESPP_EMPLOYEE_ENROLLMENT, ESPP_OFFERING_PERIOD, string>> GetEnrollmentStatusQuery()
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            return (ele, op, en, rop) => ele.WITHDRAW == "Y" ? "Withdrawn"
                            : op.ROLL_FORWARD_TO_NEW_OFFERING == "O" ? "Enrolled"
                                : !en.ROLLFWDTOOP.HasValue ? "Enrolled"
                                   : F_CONCAT.Invoke("RFwd To ", rop.OFFERINGPERIODNUM);
        }

        [Trace]
        private Expression<Func<ESPP_PAYROLL_ELECTION_HISTORY, string>> GetEnrollmentTypeQuery()
        {
            return x => x.ELECTIONTYPE == "E" ? "Enrollment Period Change"
                       : x.ENROLLMENTTYPE == "Initial" ? "Enrollment Period Change"
                       : x.ENROLLMENTTYPE;
        }

        [Trace]
        private Expression<Func<string, decimal, bool, string>> GetPayrollAmountQuery()
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            return (PERCENTORDOLLAR, ELECTIONAMT, ISMULTICURRENCYENABLED) => PERCENTORDOLLAR == "%" ? F_CONCAT.Invoke(F_TO_CHAR.Invoke(ELECTIONAMT, null), "%")
                        : PERCENTORDOLLAR == "$" ? ISMULTICURRENCYENABLED ? F_TO_CHAR.Invoke(ELECTIONAMT, null) : F_CONCAT.Invoke("$", F_TO_CHAR.Invoke(ELECTIONAMT, null))
                        : PERCENTORDOLLAR == "L" ? F_TO_CHAR.Invoke(ELECTIONAMT, null)
                        : "";
        }

        [Trace]
        private Expression<Func<string, string, bool, string>> GetElectionCurrencyQuery()
        {
            return (PERCENTORDOLLAR, CURRENCY, ISMULTICURRENCYENABLED) => PERCENTORDOLLAR == "%" ? default
                        : (ISMULTICURRENCYENABLED ? CURRENCY : default);
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, string>> GetConnectorEquityHolderPropQuery(decimal connectorKeyId)
        {
            return e => context.EMS_CONNECTOR_EQHOLDER_PROP.FirstOrDefault(
                x => x.EQUITYHOLDERID == e.EQUITYHOLDERID && x.CONNECTORKEYID == connectorKeyId).VALUE;
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, string>> GetConnectorEquityHolderPropQuery(decimal? connectorKeyId)
        {
            return connectorKeyId.HasValue
                ? GetConnectorEquityHolderPropQuery(connectorKeyId.Value)
                : x => null;
        }

        [Trace]
        private Expression<Func<EMS_EQUITYHOLDER, DateTime, DateTime?>> GetTerminationDateQuery()
        {
            var F_TO_CHAR = oracleFunctions.F_TO_CHAR;
            var F_CONCAT = oracleFunctions.F_CONCAT;

            return (x, d) => x.EMS_EQUITYHOLDER_DATA.Where(ehd => ehd.ASOFDATE <= d)
                                                      .OrderByDescending(ehd => ehd.ASOFDATE)
                                                      .FirstOrDefault().STATUSCODE == "T"
                             ? x.EMS_EQUITYHOLDER_DATA.Where(ehd => ehd.ASOFDATE <= d)
                                                      .OrderByDescending(ehd => ehd.ASOFDATE)
                                                      .FirstOrDefault().ASOFDATE
                             : (DateTime?)null;
        }

        [Trace]
        private IQueryable<ESPPEnrollmentList> GetESPPEnrollmentListFilterQuery(IQueryable<ESPPEnrollmentList> query, Dictionary<string, List<string>> filters)
        {
            // Filter by payrollAmount

            var searchItem = filters.FirstOrDefault(b => b.Key == "payrollAmount");
            if (searchItem.Value?.Count > 0)
            {
                var value = searchItem.Value[0];
                var number = value.WithoutLetters();
                if (!string.IsNullOrWhiteSpace(number))
                {
                    query = query.Where(x => x.PayrollAmount == number);
                }

                // Filter by currency code
                var letters = value.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrWhiteSpace(letters))
                {
                    query = query.Where(x => x.PayrollCurrency.Contains(letters));
                }
            }


            return query
                .Where(x => x.LastModDateTime, x => x.LastModDateTime, filters)
                .Where(x => x.ElectionDate, x => x.ElectionDate, filters)
                .Where(x => x.EnrollmentId, x => x.EnrollmentId, filters)
                .Where(x => x.EnrollmentStatus, x => x.EnrollmentStatus, filters)
                .Where(x => x.EnrollmentType, x => x.EnrollmentType, filters)
                .Where(x => x.Equityholdercode, x => x.Equityholdercode, filters)
                .Where(x => x.Name, x => x.Name, filters)
                .Where(x => x.OfferingPeriodID, x => x.OfferingPeriodID, filters)
                .Where(x => x.OpBeginDate, x => x.OpBeginDate, filters)
                .Where(x => x.OpEndDate, x => x.OpEndDate, filters)
                .Where(x => x.OpName, x => x.OpName, filters)
                //.Where(x => x.PayrollAmount, x => x.PayrollAmount, filters)
                .Where(x => x.PayrollLocation, x => x.PayrollLocation, filters)
                .Where(x => x.PayrollSiteId, x => x.PayrollSiteId, filters)
                .Where(x => x.PlanName, x => x.PlanName, filters)
                .Where(x => x.PpBeginDate, x => x.PpBeginDate, filters)
                .Where(x => x.PpEndDate, x => x.PpEndDate, filters)
                .Where(x => x.PpName, x => x.PpName, filters)
                .Where(x => x.TerminationDate, x => x.TerminationDate, filters);
        }

        [Trace]
        private IQueryable<ESPPEnrollmentList> GetESPPEnrollmentListSortQuery(IQueryable<ESPPEnrollmentList> query, string sortColumn, bool sortDescending)
        {
            var filters = new SortDTO() { SortColumn = sortColumn, SortDescending = sortDescending };

            return query.OrderBy(x => 0)
                .Sort(x => x.LastModDateTime, x => x.LastModDateTime, filters)
                .Sort(x => x.ElectionDate, x => x.ElectionDate, filters)
                .Sort(x => x.EnrollmentId, x => x.EnrollmentId, filters)
                .Sort(x => x.EnrollmentStatus, x => x.EnrollmentStatus, filters)
                .Sort(x => x.EnrollmentType, x => x.EnrollmentType, filters)
                .Sort(x => x.Equityholdercode, x => x.Equityholdercode, filters)
                .Sort(x => x.Name, x => x.Name, filters)
                .Sort(x => x.OfferingPeriodID, x => x.OfferingPeriodID, filters)
                .Sort(x => x.OpBeginDate, x => x.OpBeginDate, filters)
                .Sort(x => x.OpEndDate, x => x.OpEndDate, filters)
                .Sort(x => x.OpName, x => x.OpName, filters)
                .Sort(x => x.PayrollAmount, x => x.PayrollAmount, filters)
                .Sort(x => x.PayrollLocation, x => x.PayrollLocation, filters)
                .Sort(x => x.PayrollSiteId, x => x.PayrollSiteId, filters)
                .Sort(x => x.PlanName, x => x.PlanName, filters)
                .Sort(x => x.PpBeginDate, x => x.PpBeginDate, filters)
                .Sort(x => x.PpEndDate, x => x.PpEndDate, filters)
                .Sort(x => x.PpName, x => x.PpName, filters)
                .Sort(x => x.TerminationDate, x => x.TerminationDate, filters);
        }

        [Trace]
        public List<ESPPEmployeeEnrollmentShallow> GetESPPEnrollments(int companyId, int equityHolderId)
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
            var entities = context.Database.SqlQuery<ESPPEmployeeEnrollmentRaw>(
                @"begin pkg_espp_employeeenrollment.sp_get_by_equityholder(in_companyid => :COMPANYID, in_equityholderid => :EQUITYHOLDERID, out_recordset => :RECORDSET); end;",
                new object[] {
                    new OracleParameter("COMPANYID", companyId),
                    new OracleParameter("EQUITYHOLDERID", equityHolderId),
                    new OracleParameter("RECORDSET", OracleDbType.RefCursor, ParameterDirection.Output) }).ToList();
            var enrollments = new List<ESPPEmployeeEnrollmentShallow>();
            ESPPEmployeeEnrollmentShallow enrollment;
            var translator = new ESPPEnumTranslator();
            foreach (var entity in entities)
            {
                enrollment = new ESPPEmployeeEnrollmentShallow();
                enrollment.AsOfDate = entity.ASOFDATE;
                enrollment.EnrollmentPeriodId = entity.ENROLLMENTPERIODID.ToInt();
                enrollment.EquityHolderId = entity.EQUITYHOLDERID.ToInt();
                enrollment.FairMarketValueAtGrant = entity.FMVATGRANT;
                enrollment.GrantDate = entity.GRANTDATE;
                enrollment.Id = entity.ENROLLMENTID.ToInt();
                enrollment.OfferingPeriodId = entity.OFFERINGPERIODID.ToInt();
                enrollment.PurchasePeriodId = entity.PURCHASEPERIODID?.ToInt();
                enrollment.Status = translator.TranslateEsppEnrollmentStatus(entity.ENROLLMENTSTATUS);
                enrollment.WithrawDate = entity.WITHDRAWDATE;
                enrollments.Add(enrollment);
            }
            Log.Debug("Method: {MethodName}, Execution Time: {TotalMilliseconds} Milliseconds, Record Count: {EnrollmentCount}", System.Reflection.MethodBase.GetCurrentMethod().Name, (DateTime.Now - begin).TotalMilliseconds, enrollments.Count);
            return enrollments;
        }

        [Trace]
        public List<ESPPEnrollment> GetESPPEnrollmentsByEquityHolderId(int companyId, int equityHolderId)
        {
            var predicate = PredicateBuilder.True<ESPP_EMPLOYEE_ENROLLMENT>();
            predicate = predicate.And(x => x.EMS_EQUITYHOLDER.COMPANYID == companyId);
            predicate = predicate.And(x => x.EQUITYHOLDERID == equityHolderId);
            return QueryESPPEnrollments(predicate);
        }

        [Trace]
        private List<ESPPEnrollment> QueryESPPEnrollments(Expression<Func<ESPP_EMPLOYEE_ENROLLMENT, bool>> predicate)
        {
            var enrollments = new List<ESPPEnrollment>();
            var entities = context.ESPP_EMPLOYEE_ENROLLMENTS.AsExpandable()
                .Where(predicate).ToArray()
                .GroupBy(x => new { x.EQUITYHOLDERID, x.OFFERINGPERIODID, x.ENROLLMENTID })
                .Select(x => x.OrderByDescending(y => y.ASOFDATE).FirstOrDefault())
                .Select(x => new
                {
                    Id = x.ENROLLMENTID,
                    OfferingPeriodId = x.OFFERINGPERIODID,
                    EnrollmentPeriodId = x.ENROLLMENTPERIODID,
                    AsOfDate = x.ASOFDATE,
                    GrantDate = x.GRANTDATE,
                    FairMarketValueAtGrant = x.FMVATGRANT,
                    Status = x.ENROLLMENTSTATUS,
                    PayrollElections = context.ESPP_PAYROLL_ELECTIONS
                        .Where(y => y.ENROLLMENTID == x.ENROLLMENTID && (x.ESPP_OFFERING_PERIOD.ESPPPLANID.HasValue ?
                            y.EQUITYHOLDERID == x.EQUITYHOLDERID && y.ESPPPLANID == x.ESPP_OFFERING_PERIOD.ESPPPLANID.Value :
                            y.EQUITYHOLDERID == x.EQUITYHOLDERID))
                        .OrderBy(z => z.ASOFDATE),
                    EquityholderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    PlanId = x.ESPP_OFFERING_PERIOD.ESPPPLANID,
                    EquityholderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    FirstName = x.EMS_EQUITYHOLDER.FIRSTNAME,
                    LastName = x.EMS_EQUITYHOLDER.LASTNAME,
                    MiddleName = x.EMS_EQUITYHOLDER.MIDDLENAME,
                    EquityholderData = x.EMS_EQUITYHOLDER.EMS_EQUITYHOLDER_DATA,
                    FractionRefund = x.FRACTIONREFUND,
                    OverlimitRefund = x.OVERLIMITREFUND
                });
            var translator = new ESPPEnumTranslator();
            var equityHolderTranslator = new EquityHolderEnumTranslator();
            foreach (var entity in entities)
            {
                var enrollment = new ESPPEnrollment();
                var payrollElections = new List<ESPPElection>();
                enrollment.Id = entity.Id.ToInt();
                enrollment.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                enrollment.EnrollmentPeriodId = entity.EnrollmentPeriodId.ToInt();
                enrollment.AsOfDate = entity.AsOfDate;
                enrollment.FairMarketValueAtGrant = entity.FairMarketValueAtGrant;
                enrollment.Status = translator.TranslateEsppEnrollmentStatus(entity.Status);
                enrollment.PlanId = entity.PlanId.ToInt();
                enrollment.FractionRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.FractionRefund == null ? "N" : entity.FractionRefund);
                enrollment.OverlimitRefund = translator.TranslatePlanPostPurchaseResidualHandling(entity.OverlimitRefund == null ? "N" : entity.OverlimitRefund);
                enrollment.Equityholder = new EquityHolder()
                {
                    Id = entity.EquityholderId.ToInt(),
                    EquityHolderCode = entity.EquityholderCode,
                    FirstName = entity.FirstName,
                    LastName = entity.LastName,
                    MiddleName = entity.MiddleName,
                    EquityHolderCompanyInfo = new EquityHolderCompanyInfo()
                    {
                        Status = equityHolderTranslator.TranslateEquityHolderStatus(entity.EquityholderData.Where(x =>
                                        x.ASOFDATE == entity.EquityholderData.Max(y => y.ASOFDATE)).Max(x => x.STATUSCODE))
                    }
                };
                foreach (var electionEntity in entity.PayrollElections)
                {
                    var election = new ESPPElection();
                    election.ElectionDate = electionEntity.ASOFDATE;
                    election.ElectionAmount = electionEntity.ELECTIONAMT;
                    election.ElectionContributionMethod = translator.TranslateElectionContributionMethod(electionEntity.PERCENTORDOLLAR);
                    election.ElectionTypes = new List<EnrollmentElectionType>();
                    if (election.ElectionContributionMethod == ElectionContributionMethod.Dollar || election.ElectionContributionMethod == ElectionContributionMethod.Percentage)
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.PayrollChange);
                    }
                    if (election.ElectionContributionMethod == ElectionContributionMethod.LumpSum)
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.LumpSum);
                    }
                    if (electionEntity.WITHDRAW == "Y")
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.Withdraw);
                    }
                    if (electionEntity.REFUND == "Y")
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.Refund);
                    }
                    if (electionEntity.SUSPEND == "Y")
                    {
                        election.ElectionTypes.Add(EnrollmentElectionType.Suspend);
                        election.EsppContributionStatus = ESPPElectionStatus.SuspendPayrollContributions;
                    }
                    else if (electionEntity.WITHDRAW == "Y")
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.WithdrawFromOfferingPeriod;
                    }
                    else
                    {
                        election.EsppContributionStatus = ESPPElectionStatus.None;
                    }
                    election.ElectionSource = translator.TranslateElectionSource(electionEntity.SYSENTRYSOURCE);
                    election.EsppPlanId = enrollment.PlanId;
                    election.EnrollmentPeriodId = enrollment.EnrollmentPeriodId;
                    election.EnrollmentId = electionEntity.ENROLLMENTID.ToInt();
                    election.EquityHolderId = electionEntity.EQUITYHOLDERID.ToInt();
                    election.OfferingPeriodId = entity.OfferingPeriodId.ToInt();
                    election.ElectionId = electionEntity.PAYROLLELECTIONID.ToInt();
                    payrollElections.Add(election);
                }
                enrollment.PayrollElections = payrollElections;
                enrollments.Add(enrollment);
            }
            return enrollments;
        }
    }
}
