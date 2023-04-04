using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents.Enums;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Extensions;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities.Extensions;
using LinqKit;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CompanyContactRepository : ICompanyContactRepository
    {
        private readonly IOracleContext _oracleContext;
        private readonly IEquityHolderQueryFactory _equityHolderQueryFactory;
        private readonly IContactInfoDal _contactInfoDal;
        private readonly ICompanyContactDal _companyContactDal;
        private readonly ILookupDal _lookupDal;
        private readonly ILogger<CompanyContactRepository> _logger;

        public CompanyContactRepository(
            IOracleContext oracleContext,
            IContactInfoDal contactInfoDal,
            ICompanyContactDal companyContactDal,
            ILookupDal lookupDal,
            ILogger<CompanyContactRepository> logger,
            IEquityHolderQueryFactory equityHolderQueryFactory)
        {
            _oracleContext = oracleContext;
            _equityHolderQueryFactory = equityHolderQueryFactory;
            _contactInfoDal = contactInfoDal;
            _lookupDal = lookupDal;
            _companyContactDal = companyContactDal;
            _logger = logger;
        }

        [Transaction]
        public async Task<ISaveResult> CreateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            var contact = new COMPANY_CONTACT()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                COMPANYID = companyId,
                JOBTITLELOOKUPVALUEID = companyContact.JobTitle?.Id,
                ISACTIVE = companyContact.IsActive ? "Y" : "N",
                LASTMODIFIEDUSERID = userId,
            };

            if (companyContact.EquityHolderId.HasValue)
            {
                contact.EQUITYHOLDERID = companyContact.EquityHolderId.Value;
                contact.RecipientAuthType = RecipientAuth.Portal;
            }
            else
            {
                contact.COMPANYNAME = companyContact.CompanyName;
                contact.RecipientAuthType = companyContact.AuthType;
                contact.ContactInfo = new BS__EMS_CONTACT_INFO()
                {
                    CONTACTINFOID = _oracleContext.Database.SqlQuery<decimal>("select seq_bs__ems_contact_info.nextval from dual").FirstOrDefault(),
                    EMAILADDRESS = companyContact.Email,
                    FIRSTNAME = companyContact.FirstName,
                    LASTNAME = companyContact.LastName,
                    CELLPHONE = companyContact.Phone,
                };
            }

            contact.DistributionGroups = companyContact.DistributionGroups
                .Select(x => new COMPANY_CONTACT_DISTGROUP()
                {
                    ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact_distgroup.nextval from dual").FirstOrDefault(),
                    CompanyContact = contact,
                    DISTGROUPLOOKUPVALUEID = x.Id,
                }).ToList();

            _oracleContext.COMPANY_CONTACT.Add(contact);

            var result = await _oracleContext.SaveChangesAsync(cancellationToken);
            return new SaveResult(result, (int)contact.ID);
        }

        public async Task<ISaveResult> UpdateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            var result = new SaveResult();
            var entity = _oracleContext.COMPANY_CONTACT
                .FirstOrDefault(x => x.COMPANYID == companyId && x.ID == companyContact.Id);

            if (entity == null)
            {
                result.Errors.Add("Company Contact not found");
                return result;
            }

            entity.ISACTIVE = companyContact.IsActive ? "Y" : "N";
            entity.LASTMODIFIEDDATE = DateTime.Now;
            entity.LASTMODIFIEDUSERID = userId;

            var removedDistributionGroups = entity.DistributionGroups
                .Where(x => !companyContact.DistributionGroups.Any(x1 => x1.Id == x.ID));
            _oracleContext.COMPANY_CONTACT_DISTGROUP.RemoveRange(removedDistributionGroups);

            var newDistributionGroups = companyContact.DistributionGroups
                .Where(x => !entity.DistributionGroups.Any(x1 => x1.ID == x.Id))
                .Select(x => new COMPANY_CONTACT_DISTGROUP()
                {
                    ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact_distgroup.nextval from dual").FirstOrDefault(),
                    CompanyContact = entity,
                    DISTGROUPLOOKUPVALUEID = x.Id,
                }).ToList();
            entity.DistributionGroups.AddRange(newDistributionGroups);

            if (!entity.EQUITYHOLDERID.HasValue)
            {
                entity.ContactInfo.CELLPHONE = companyContact.Phone;
                entity.ContactInfo.EMAILADDRESS = companyContact.Email;
                entity.ContactInfo.FIRSTNAME = companyContact.FirstName;
                entity.ContactInfo.LASTNAME = companyContact.LastName;
                entity.COMPANYNAME = companyContact.CompanyName;
                entity.RecipientAuthType = companyContact.AuthType;
                entity.JOBTITLELOOKUPVALUEID = companyContact.JobTitle?.Id;
            }

            var recordsChanges = await _oracleContext.SaveChangesAsync(cancellationToken);
            return new SaveResult(recordsChanges, (int)entity.ID);
        }

        [Transaction]
        public async Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default)
        {
            if (searchTerm == null) searchTerm = string.Empty;

            var searchPredicate = PredicateBuilder.False<EMS_EQUITYHOLDER>();
            foreach (var term in searchTerm.Split(' ', ',').Select(x => x.Trim().ToUpper()))
            {
                searchPredicate = searchPredicate
                    .Or(x => x.FIRSTNAME.ToUpper().Contains(term))
                    .Or(x => x.LASTNAME.ToUpper().Contains(term))
                    .Or(x => x.EQUITYHOLDERCODE.ToUpper().Contains(term))
                    .Or(x => x.EMAILADDRESS.ToUpper().Contains(term));
                if (int.TryParse(term, out int id))
                {
                    searchPredicate = searchPredicate.Or(x => x.EQUITYHOLDERID == id);
                }
            }

            var predicate = PredicateBuilder.True<EMS_EQUITYHOLDER>()
                .And(x => x.COMPANYID == companyId)
                .And(x => x.FIRSTNAME != null)
                .And(x => x.LASTNAME != null)
                .And(x => x.EMAILADDRESS != null)
                .And(searchPredicate);

            var lookupSelector = _equityHolderQueryFactory.LookupCategoryValueSelector();

            var query = _oracleContext.EMS_EQUITYHOLDERS.AsNoTracking()
                .AsExpandable()
                .Where(predicate)
                .Select(x => new EquityHolderSlice()
                {
                    Id = (int)x.EQUITYHOLDERID,
                    FirstName = x.FIRSTNAME,
                    LastName = x.LASTNAME,
                    MiddleName = x.MIDDLENAME,
                    EquityHolderCode = x.EQUITYHOLDERCODE,
                    EmailAddress = x.EMAILADDRESS,
                    Title = lookupSelector.Invoke(x, LookupCategory.JobTitle, DateTime.Now),
                    DateOfBirth = x.DATEOFBIRTH,
                    IsLinkedToCompanyContact = _oracleContext.COMPANY_CONTACT
                        .Any(c => c.EQUITYHOLDERID == x.EQUITYHOLDERID),
                })
                .OrderBy(x => x.IsLinkedToCompanyContact) // unused items on top
                .Take(count);

            return await query.ToListAsync(cancellationToken);
        }

        [Transaction]
        public async Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default)
        {
            var result = new SaveResult();

            _logger.LogInformation("Deleting company contact {companyContactId} for company {companyId}...", companyContactId, companyId);

            try
            {
                var isLinkedToPackageEnvelope = _companyContactDal.IsLinkedToPackageEnvelope();
                var entities = _oracleContext.COMPANY_CONTACT.AsExpandable()
                    .Where(x => !isLinkedToPackageEnvelope.Invoke(x)
                             && x.COMPANYID == companyId
                             && x.ID == companyContactId);

                var removed = _oracleContext.COMPANY_CONTACT.RemoveRange(entities);
                var deletedIds = removed.Select(x => (int)x.ID).ToList();
                result.RecordsChanged += await _oracleContext.SaveChangesAsync(cancellationToken);
                result.CreatedIds.AddRange(deletedIds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting company contact {companyContactId} on company {companyId}.", companyContactId, companyId);
                result.Errors.Add("Database error during delete operation.");
            }

            return result;
        }

        [Transaction]
        public async Task<(int totalCount, IList<CompanyContact> pageData)> GetCompanyContacts
            (int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default)
        {
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();
            var contactInfoDisplayNameSelector = _contactInfoDal.DisplayNameSelector();
            var equityHolderDisplayNameSelector = _equityHolderQueryFactory.DisplayNameSelector();
            var lookupValueSelector = _lookupDal.GetLookupValueSelector();
            var isLinkedToPackageEnvelopeSelector = _companyContactDal.IsLinkedToPackageEnvelope();

            var baseQuery = _oracleContext.COMPANY_CONTACT
                .AsNoTracking().AsExpandable()
                .Where(x => x.COMPANYID == companyId)
                .Where(x => x.EQUITYHOLDERID != null || x.CONTACTINFOID != null) // Safety as equityholderid gets nulled out when equity holder is deleted
                .Select(x => new CompanyContact()
                {
                    Id = (int)x.ID,
                    CompanyId = (int)x.COMPANYID,
                    ContactInfoId = (int?)x.CONTACTINFOID,
                    EquityHolderId = (int?)x.EQUITYHOLDERID,
                    EquityHolderCode = x.EquityHolder.EQUITYHOLDERCODE,
                    AuthType = x.RecipientAuthType,
                    IsActive = x.ISACTIVE == "Y",
                    CompanyName = x.EQUITYHOLDERID == null
                        ? x.COMPANYNAME
                        : x.EquityHolder.BS__EMS_COMPANY.COMPANYNAME,
                    FirstName = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.FIRSTNAME
                        : x.EquityHolder.FIRSTNAME,
                    MiddleName = x.EQUITYHOLDERID == null
                        ? null // TODO
                        : x.EquityHolder.MIDDLENAME,
                    LastName = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.LASTNAME
                        : x.EquityHolder.LASTNAME,
                    DisplayName = x.EQUITYHOLDERID == null
                        ? contactInfoDisplayNameSelector.Invoke(x.ContactInfo)
                        : equityHolderDisplayNameSelector.Invoke(x.EquityHolder),
                    Email = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.EMAILADDRESS
                        : x.EquityHolder.EMAILADDRESS,
                    Phone = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.CELLPHONE
                        : locationSelector.Invoke(x.EquityHolder, "R", DateTime.Now).CELLPHONE,
                    DateOfBirth = x.EQUITYHOLDERID == null
                        ? null // TODO
                        : x.EquityHolder.DATEOFBIRTH,
                    JobTitle = x.EQUITYHOLDERID == null
                        ? lookupValueSelector.Invoke(x.JobTitleLookupValue)
                        : x.EquityHolder.EMS_EQUITYHOLDER_LOOKUP_CATEG
                             .Where(y => y.ASOFDATE <= DateTime.Now && y.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle)
                             .OrderByDescending(y => y.ASOFDATE)
                             .Select(y => lookupValueSelector.Invoke(y.BS__LOOKUP_VALUE))
                             .FirstOrDefault(),
                    DistributionGroups = x.DistributionGroups
                        .Select(y => lookupValueSelector.Invoke(y.DistGroupLookupValue))
                        .OrderBy(y => y.Value)
                        .ToList(),
                    IsLinkedToPackageEnvelope = isLinkedToPackageEnvelopeSelector.Invoke(x),
                });

            var filterQuery = baseQuery
                .Where(x => x.Id, x => x.Id, filters)
                .Where(x => x.DisplayName, x => x.DisplayName, filters)
                .Where(x => x.EquityHolderCode, x => x.EquityHolderCode, filters)
                .Where(x => x.Phone, x => x.Phone, filters)
                .Where(x => x.Email, x => x.Email, filters)
                .Where(x => x.CompanyName, x => x.CompanyName, filters)
                .WhereEnum(x => x.AuthType, x => x.AuthType, (RecipientAuth x) => x, filters, (x1, x2) => x1 == x2);

            if (filters != null)
            {
                if (filters.ContainsKey("distributionGroups") && filters["distributionGroups"].Any())
                {
                    var filterValues = filters["distributionGroups"];
                    filterQuery = filterQuery
                        .Where(x => x.DistributionGroups.Select(d => d.Value).Intersect(filterValues).Any());
                }

                if (filters.ContainsKey("isActive") && filters["isActive"].Any())
                {
                    var filterValues = filters["isActive"].Select(x => x == "Yes");
                    filterQuery = filterQuery.Where(x => filterValues.Any(d => x.IsActive == d));
                }

                if (filters.ContainsKey("jobTitle") && filters["jobTitle"].Any())
                {
                    var filterValues = filters["jobTitle"];
                    filterQuery = filterQuery.Where(x => filterValues.Any(d => x.JobTitle.Value == d));
                }
            }

            var sortQuery = string.IsNullOrWhiteSpace(sort?.SortColumn)
                ? filterQuery.OrderByDescending(x => x.Id) // new on top by default
                : filterQuery.OrderBy(x => 0)
                    .Sort(x => x.DisplayName, x => x.DisplayName.ToUpper(), sort)
                    .Sort(x => x.EquityHolderCode, x => x.EquityHolderCode.ToUpper(), sort)
                    .Sort(x => x.Phone, sort)
                    .Sort(x => x.Email, x => x.Email.ToUpper(), sort)
                    .Sort(x => x.CompanyName, x => x.CompanyName.ToUpper(), sort)
                    .Sort(x => x.IsActive, sort)
                    .Sort(x => x.AuthType, sort)
                    .Sort(x => x.JobTitle, x => x.JobTitle.Value.ToUpper(), sort)
                    .Sort(x => x.DistributionGroups, x => x.DistributionGroups.Min(d => d.Value).ToUpper(), sort);

            var query = sortQuery.Skip((page - 1) * pageSize).Take(pageSize);

            var totalCount = await filterQuery.CountAsync(cancellationToken);
            var pageData = await query.ToListAsync(cancellationToken);

            return (totalCount, pageData);
        }

        [Transaction]
        public bool IsEquityHolderContactExists(int companyId, int equityHolderId)
        {
            return _oracleContext.COMPANY_CONTACT
                .Any(x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
        }

        [Transaction]
        public bool IsValidEquityHolderId(int companyId, int equityHolderId)
        {
            return _oracleContext.EMS_EQUITYHOLDERS
                .Any(x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
        }

        [Transaction]
        public bool IsValidJobTitleId(int companyId, int lookupId)
        {
            return _oracleContext.BS__LOOKUP_VALUES
                .Any(x => x.COMPANYID == companyId
                       && x.LOOKUPID == lookupId
                       && x.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle);
        }

        [Transaction]
        public bool IsValidDistributionGroupIds(int companyId, List<int> lookupIds)
        {
            var entities = _oracleContext.BS__LOOKUP_VALUES
                .Where(x => x.COMPANYID == companyId
                         && lookupIds.Contains((int)x.LOOKUPID)
                         && x.LOOKUPCATEGORYID == (int)LookupCategory.DistributionGroup);

            return entities.Count() == lookupIds.Count;
        }
    }
}
