using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Documents.Enums;
using EM.Entities.Companies;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Extensions;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities;
using EM.Utilities.Extensions;
using LinqKit;
using Microsoft.Extensions.Logging;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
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
        private static readonly LazyEnumLookup<RecipientAuth> _documentAuthLookup = new LazyEnumLookup<RecipientAuth>();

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
        public ContactInfoCompanyContact CreateCompanyContact(int companyId, CreateContactInfoContact companyContact)
        {
            var dgValues = _oracleContext.BS__LOOKUP_VALUES
                .Where(this.GetDistributionGroups(companyId))
                .Where(v => companyContact.DistributionGroupIds.Contains((int)v.LOOKUPID))
                .ToList();

            BS__LOOKUP_VALUE jobTitle = _oracleContext.BS__LOOKUP_VALUES
                .Where(this.GetJobTitles(companyId))
                .FirstOrDefault(lv => lv.LOOKUPID == companyContact.JobTitleId);
            BS__EMS_COMPANY company = _oracleContext.BS__EMS_COMPANIES.Single(c => c.COMPANYID == companyId);

            var contact = new COMPANY_CONTACT()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                Company = company,
                COMPANYNAME = companyContact.CompanyName,
                ContactInfo = new BS__EMS_CONTACT_INFO()
                {
                    CONTACTINFOID = _oracleContext.Database.SqlQuery<decimal>("select seq_bs__ems_contact_info.nextval from dual").FirstOrDefault(),
                    EMAILADDRESS = companyContact.Email,
                    FIRSTNAME = companyContact.FirstName,
                    LASTNAME = companyContact.LastName,
                    CELLPHONE = companyContact.Phone,
                },
                JobTitleLookupValue = jobTitle,
                ISACTIVE = companyContact.IsActive ? "Y" : "N",
                LASTMODIFIEDDATE = DateTime.Now,
                RecipientAuthType = companyContact.AuthType
            };
            var distGroups = dgValues.Select(dg => new COMPANY_CONTACT_DISTGROUP()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact_distgroup.nextval from dual").FirstOrDefault(),
                CompanyContact = contact,
                DistGroupLookupValue = dg
            }).ToList();
            contact.DistributionGroups = distGroups;

            using (var tx = _oracleContext.Database.BeginTransaction())
            {
                _oracleContext.BS__EMS_CONTACT_INFO.Add(contact.ContactInfo);
                _oracleContext.COMPANY_CONTACT.Add(contact);
                _oracleContext.COMPANY_CONTACT_DISTGROUP.AddRange(distGroups);

                contact.COMPANYID = contact.Company.COMPANYID;
                contact.CONTACTINFOID = contact.ContactInfo.CONTACTINFOID;
                contact.JOBTITLELOOKUPVALUEID = contact.JobTitleLookupValue?.LOOKUPID;

                _oracleContext.SaveChanges();
                tx.Commit();
            }

            return new ContactInfoCompanyContact()
            {
                CompanyId = (int)company.COMPANYID,
                CompanyName = contact.COMPANYNAME,
                ContactInfoId = (int)contact.ContactInfo.CONTACTINFOID,
                IsActive = contact.ISACTIVE == "Y",
                DistributionGroupIds = contact.DistributionGroups.Select(dg => (int)dg.DistGroupLookupValue.LOOKUPID).ToList(),
                Id = (int)contact.ID,
                JobTitleId = (int?)contact.JobTitleLookupValue?.LOOKUPID,
                LastModifiedDate = contact.LASTMODIFIEDDATE,
                AuthType = contact.RecipientAuthType
            };
        }

        [Transaction]
        public EquityHolderCompanyContact CreateCompanyContact(int companyId, CreateEquityHolderCompanyContact companyContact)
        {
            var dgValues = _oracleContext.BS__LOOKUP_VALUES
                .Where(this.GetDistributionGroups(companyId))
                .Where(v => companyContact.DistributionGroupIds.Contains((int)v.LOOKUPID))
                .ToList();
            EMS_EQUITYHOLDER eqtHolder = _oracleContext.EMS_EQUITYHOLDERS.Single(eqh => eqh.EQUITYHOLDERID == companyContact.EquityHolderId);
            BS__EMS_COMPANY company = _oracleContext.BS__EMS_COMPANIES.Single(c => c.COMPANYID == companyId);

            var contact = new COMPANY_CONTACT()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                Company = company,
                ISACTIVE = companyContact.IsActive ? "Y" : "N",
                EquityHolder = eqtHolder,
                EQUITYHOLDERID = eqtHolder.EQUITYHOLDERID,
                LASTMODIFIEDDATE = DateTime.Now,
                RecipientAuthType = companyContact.AuthType
            };
            contact.DistributionGroups = dgValues.Select(dg => new COMPANY_CONTACT_DISTGROUP()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact_distgroup.nextval from dual").FirstOrDefault(),
                CompanyContact = contact,
                DistGroupLookupValue = dg
            }).ToList();

            using (var tx = _oracleContext.Database.BeginTransaction())
            {
                _oracleContext.COMPANY_CONTACT_DISTGROUP.AddRange(contact.DistributionGroups);
                _oracleContext.COMPANY_CONTACT.Add(contact);
                _oracleContext.SaveChanges();
                tx.Commit();
            }

            return new EquityHolderCompanyContact()
            {
                CompanyId = (int)company.COMPANYID,
                IsActive = contact.ISACTIVE == "Y",
                DistributionGroupIds = contact.DistributionGroups.Select(dg => (int)dg.ID).ToList(),
                EquityHolderId = (int)eqtHolder.EQUITYHOLDERID,
                Id = (int)contact.ID,
                LastModifiedDate = contact.LASTMODIFIEDDATE,
                AuthType = contact.RecipientAuthType
            };
        }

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
        public ICompanyContact GetContact(int companyId, int id)
        {
            return this.GetContactsQuery(companyId, new Dictionary<string, List<string>>())
                .Where(cc => cc.Contact.ID == id)
                .ToList()
                .Select(e => this.ContactFromEntity(e))
                .FirstOrDefault();
        }

        [Obsolete]
        [Transaction]
        public (int totalCount, List<ICompanyContact> pageData) GetContacts(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort)
        {
            var query = this.GetContactsQuery(companyId, filters);
            var count = query.Count();

            switch (sort.SortColumn)
            {
                case "displayName":
                    query = sort.SortDescending ? query.OrderByDescending(c => new { c.LastName, c.FirstName }) : query.OrderBy(c => new { c.LastName, c.FirstName });
                    break;
                case "equityHolderCode":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.EquityHolder.EQUITYHOLDERCODE) : query.OrderBy(c => c.EquityHolder.EQUITYHOLDERCODE);
                    break;
                case "jobTitle":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.JobTitle.VALUE) : query.OrderBy(c => c.JobTitle.VALUE);
                    break;
                case "distributionGroups":
                    query = sort.SortDescending
                        ? query.OrderByDescending(c => c.Contact.DistributionGroups.Min(dg => dg.DistGroupLookupValue.VALUE))
                        : query.OrderBy(c => c.Contact.DistributionGroups.Min(dg => dg.DistGroupLookupValue.VALUE));
                    break;
                case "email":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.Email) : query.OrderBy(c => c.Email);
                    break;
                case "phone":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.CellPhone) : query.OrderBy(c => c.CellPhone);
                    break;
                case "lastModifiedDate":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.Contact.LASTMODIFIEDDATE) : query.OrderBy(c => c.Contact.LASTMODIFIEDDATE);
                    break;
                case "companyName":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.CompanyName) : query.OrderBy(c => c.CompanyName);
                    break;
                case "active":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.IsActive) : query.OrderBy(c => c.IsActive);
                    break;
                case "authType":
                    query = sort.SortDescending ? query.OrderByDescending(c => c.RecipientAuth) : query.OrderBy(c => c.RecipientAuth);
                    break;
                default:
                    query = sort.SortDescending ? query.OrderByDescending(c => c.Contact.ID) : query.OrderBy(c => c.Contact.ID);
                    break;
            }
            return (count, query
                .Skip(pageSize * (page - 1))
                .Take(pageSize)
                .ToList()
                .Select(e => this.ContactFromEntity(e))
                .ToList());
        }

        [Transaction]
        public async Task<(int totalCount, IList<CompanyContactList> pageData)> GetContactsAsync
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
                .Select(x => new CompanyContactList()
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
        public bool ContactExists(int companyId, int equityHolderId)
        {
            return _oracleContext.COMPANY_CONTACT
                .Any(x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
        }

        [Transaction]
        public bool EquityHolderExists(int companyId, int equityHolderId)
        {
            return _oracleContext.EMS_EQUITYHOLDERS
                .Any(x => x.COMPANYID == companyId && x.EQUITYHOLDERID == equityHolderId);
        }

        [Transaction]
        public ContactInfoCompanyContact UpdateContact(int companyID, UpdateContactInfoContact updateCompanyContact)
        {
            var contact = this.UpdateCommonContact(companyID, updateCompanyContact);
            contact.ContactInfo.CELLPHONE = updateCompanyContact.Phone;
            contact.ContactInfo.EMAILADDRESS = updateCompanyContact.Email;
            contact.ContactInfo.FIRSTNAME = updateCompanyContact.FirstName;
            contact.ContactInfo.LASTNAME = updateCompanyContact.LastName;
            contact.JOBTITLELOOKUPVALUEID = _oracleContext.BS__LOOKUP_VALUES
                .Where(this.GetJobTitles(companyID))
                .FirstOrDefault(lv => lv.LOOKUPID == updateCompanyContact.JobTitleId)?.LOOKUPID;
            contact.COMPANYNAME = updateCompanyContact.CompanyName;
            _oracleContext.SaveChanges();

            return this.GetContact(companyID, (int)contact.ID) as ContactInfoCompanyContact;
        }

        [Transaction]
        public EquityHolderCompanyContact UpdateContact(int companyID, UpdateEquityHolderCompanyContact updateCompanyContact)
        {
            var contact = this.UpdateCommonContact(companyID, updateCompanyContact);
            _oracleContext.SaveChanges();
            return this.GetContact(companyID, (int)contact.ID) as EquityHolderCompanyContact;
        }

        [Trace]
        private COMPANY_CONTACT UpdateCommonContact(int companyID, UpdateCompanyContact updateCompanyContact)
        {
            var contact = _oracleContext.COMPANY_CONTACT.FirstOrDefault(cc => cc.COMPANYID == companyID && updateCompanyContact.Id == cc.ID);
            if (contact == null)
            {
                return null;
            }

            var effectiveDgs = _oracleContext.BS__LOOKUP_VALUES.Where(this.GetDistributionGroups(companyID))
                .Where(dg => updateCompanyContact.DistributionGroupIds.Contains((int)dg.LOOKUPID))
                .ToList();

            var removeDgs = contact.DistributionGroups.Where(dg => !updateCompanyContact.DistributionGroupIds.Contains((int)dg.DISTGROUPLOOKUPVALUEID)).ToList();
            var addDgs = effectiveDgs.Where(dg => contact.DistributionGroups.All(cdg => cdg.DISTGROUPLOOKUPVALUEID != dg.LOOKUPID))
                .Select(dg => new COMPANY_CONTACT_DISTGROUP()
                {
                    ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact_distgroup.nextval from dual").FirstOrDefault(),
                    CompanyContact = contact,
                    DistGroupLookupValue = dg
                })
                .ToList();

            _oracleContext.COMPANY_CONTACT_DISTGROUP.RemoveRange(removeDgs);
            _oracleContext.COMPANY_CONTACT_DISTGROUP.AddRange(addDgs);

            contact.ISACTIVE = updateCompanyContact.IsActive ? "Y" : "N";
            contact.LASTMODIFIEDDATE = DateTime.Now;
            contact.RecipientAuthType = updateCompanyContact.AuthType;

            return contact;
        }

        [Trace]
        private IQueryable<CompanyContactQueryEntity> GetContactsQuery(int companyId, Dictionary<string, List<string>> filters)
        {
            var dprContactIds = _oracleContext.DOCUMENT_PACKAGE_RECIPIENTS
                .OfType<DocumentPackageRecipientCompanyContact>()
                .Where(p => p.COMPANY_CONTACT.COMPANYID == companyId)
                .Select(p => p.COMPANYCONTACTID)
                .Distinct();

            var dprlContactIds = _oracleContext.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkCompanyContact>()
                .Select(l => l.COMPANYCONTACTID)
                .Distinct();

            var derContactIds = _oracleContext.DOCUMENT_ENVELOPE_RCPT_LINKS
                .Where(e => e.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.CompanyContact)
                .Select(e => e.ENTITYLINKID)
                .Distinct();

            var linkedContactIds = dprContactIds.Union(dprlContactIds).Union(derContactIds).ToList();
            var locationSelector = _equityHolderQueryFactory.GetEquityHolderLocationSelector();

            var query = _oracleContext.COMPANY_CONTACT
                .Where(x => x.COMPANYID == companyId)
                .Where(x => x.EQUITYHOLDERID != null || x.CONTACTINFOID != null) // Safety as equityholderid gets nulled out when equity holder is deleted
                .AsExpandable()
                .Select(x => new CompanyContactQueryEntity()
                {
                    Contact = x,
                    EquityHolder = x.EquityHolder,
                    ContactInfo = x.ContactInfo,
                    IsActive = x.ISACTIVE,
                    IsLinkedToPackageEnvelope = linkedContactIds.Contains(x.ID),
                    RecipientAuth = x.RecipientAuthType,
                    CompanyName = x.EQUITYHOLDERID == null
                        ? x.COMPANYNAME
                        : x.EquityHolder.BS__EMS_COMPANY.COMPANYNAME,
                    FirstName = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.FIRSTNAME
                        : x.EquityHolder.FIRSTNAME,
                    LastName = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.LASTNAME
                        : x.EquityHolder.LASTNAME,
                    Email = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.EMAILADDRESS
                        : x.EquityHolder.EMAILADDRESS,
                    CellPhone = x.EQUITYHOLDERID == null
                        ? x.ContactInfo.CELLPHONE
                        : locationSelector.Invoke(x.EquityHolder, "R", DateTime.Now).CELLPHONE,
                    JobTitle = x.EQUITYHOLDERID == null
                        ? x.JobTitleLookupValue
                        : x.EquityHolder.EMS_EQUITYHOLDER_LOOKUP_CATEG
                            .Where(y => y.ASOFDATE <= DateTime.Now && y.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle)
                            .OrderByDescending(y => y.ASOFDATE)
                            .FirstOrDefault()
                            .BS__LOOKUP_VALUE,
                });

            foreach (KeyValuePair<string, List<string>> filter in filters ?? new Dictionary<string, List<string>>())
            {
                if (!filter.Value.Any())
                {
                    continue;
                }

                // Keys are from UI layer, should have some way to map UI layer to repo layer.
                switch (filter.Key)
                {
                    case "displayName":
                        string[] displayValues = filter.Value.First().Split(',');
                        string lastNameValue = displayValues.First().Trim().ToUpper();
                        string firstNameValue = displayValues.ElementAtOrDefault(1)?.Trim().ToUpper();
                        if (string.IsNullOrEmpty(firstNameValue))
                        {
                            query = query.Where(c => c.LastName.ToUpper().Contains(lastNameValue) || c.FirstName.ToUpper().Contains(lastNameValue));
                        }
                        else
                        {
                            query = query.Where(c => c.LastName.ToUpper().Contains(lastNameValue) && c.FirstName.ToUpper().Contains(firstNameValue));
                        }
                        break;
                    case "equityHolderCode":
                        var filterValue = filter.Value.First().Trim().ToUpper();
                        query = query.Where(c => c.EquityHolder.EQUITYHOLDERCODE.ToUpper().Contains(filterValue));
                        break;
                    case "equityHolderId":
                        var equityHolderId = filter.Value.First().Trim().ToInt();
                        query = query.Where(c => c.EquityHolder.EQUITYHOLDERID == equityHolderId);
                        break;
                    case "jobTitle":
                        var jobTitleValues = _oracleContext.BS__LOOKUP_VALUES.Where(lv => lv.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle &&
                                lv.COMPANYID == companyId &&
                                filter.Value.Contains(lv.VALUE)
                            )
                            .Select(lv => lv.LOOKUPID)
                            .ToList();
                        query = query.Where(c => jobTitleValues.Contains(c.JobTitle.LOOKUPID));
                        break;
                    case "distributionGroups":
                        List<string> dgFilter = filter.Value;
                        var contactIds = _oracleContext.COMPANY_CONTACT
                            .Where(c => c.COMPANYID == companyId && c.DistributionGroups.Any(dg => dgFilter.Contains(dg.DistGroupLookupValue.VALUE)))
                            .Select(c => c.ID)
                            .ToList();
                        query = query.Where(c => contactIds.Contains(c.Contact.ID));
                        break;
                    case "companyName":
                        string companyFilterValue = filter.Value.First().Trim().ToUpper();
                        query = query.Where(c => c.CompanyName.ToUpper().Contains(companyFilterValue));
                        break;
                    case "email":
                        var emailFilter = filter.Value.First().Trim().ToUpper();
                        query = query.Where(c => c.Email.ToUpper().Contains(emailFilter));
                        break;
                    case "phone":
                        var phoneFilter = filter.Value.First().Trim().ToUpper();
                        query = query.Where(c => c.CellPhone.ToUpper().Contains(phoneFilter));
                        break;
                    case "lastModifiedDate":
                        var start = DateTime.TryParse(filter.Value.First(), out DateTime temp) ? temp : DateTime.MinValue;
                        var end = DateTime.TryParse(filter.Value.ElementAtOrDefault(1), out temp) ? temp : DateTime.MaxValue;
                        query = query.Where(c => c.Contact.LASTMODIFIEDDATE >= start && c.Contact.LASTMODIFIEDDATE <= end);
                        break;
                    case "active":
                        var activeFilters = filter.Value.Select(v => v.ToUpper() == "YES" ? true : false).Distinct().ToList();
                        query = query.Where(c => activeFilters.Contains(c.IsActive == "Y"));
                        break;
                    case "authType":
                        var docAuthTypes = filter.Value.Select(v => _documentAuthLookup.Value[v.ToUpper()]).ToList();
                        query = query.Where(c => docAuthTypes.Contains(c.RecipientAuth));
                        break;
                    default:
                        break;
                }
            }

            return query;
        }

        [Trace]
        private Expression<Func<BS__LOOKUP_VALUE, bool>> GetDistributionGroups(int companyId) => lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == (int)LookupCategory.DistributionGroup;

        [Trace]
        private Expression<Func<BS__LOOKUP_VALUE, bool>> GetJobTitles(int companyId) => lv => lv.COMPANYID == companyId && lv.LOOKUPCATEGORYID == (int)LookupCategory.JobTitle;

        [Trace]
        private ICompanyContact ContactFromEntity(CompanyContactQueryEntity entity)
        {
            return entity.EquityHolder != null ? (ICompanyContact)new EquityHolderCompanyContact()
            {
                CompanyId = (int)entity.Contact.COMPANYID,
                DistributionGroupIds = entity.Contact.DistributionGroups.Select(dg => (int)dg.DISTGROUPLOOKUPVALUEID).ToList(),
                EquityHolderId = (int)entity.EquityHolder.EQUITYHOLDERID,
                Id = (int)entity.Contact.ID,
                IsActive = entity.IsActive == "Y",
                LastModifiedDate = entity.Contact.LASTMODIFIEDDATE,
                AuthType = entity.RecipientAuth,
                IsLinkedToPackageEnvelope = entity.IsLinkedToPackageEnvelope
            } : (ICompanyContact)new ContactInfoCompanyContact()
            {
                CompanyId = (int)entity.Contact.COMPANYID,
                DistributionGroupIds = entity.Contact.DistributionGroups.Select(dg => (int)dg.DISTGROUPLOOKUPVALUEID).ToList(),
                Id = (int)entity.Contact.ID,
                IsActive = entity.IsActive == "Y",
                LastModifiedDate = entity.Contact.LASTMODIFIEDDATE,
                CompanyName = entity.Contact.COMPANYNAME,
                ContactInfoId = (int)entity.ContactInfo.CONTACTINFOID,
                Email = entity.Email,
                FirstName = entity.FirstName,
                JobTitleId = (int?)entity.JobTitle?.LOOKUPID,
                LastName = entity.LastName,
                Phone = entity.CellPhone,
                AuthType = entity.RecipientAuth,
                IsLinkedToPackageEnvelope = entity.IsLinkedToPackageEnvelope
            };
        }

        private class CompanyContactQueryEntity
        {
            public COMPANY_CONTACT Contact { get; set; }
            public EMS_EQUITYHOLDER EquityHolder { get; set; }
            public BS__EMS_CONTACT_INFO ContactInfo { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string CompanyName { get; set; }
            public BS__LOOKUP_VALUE JobTitle { get; set; }
            public string Email { get; set; }
            public string CellPhone { get; set; }
            public string IsActive { get; set; }
            public RecipientAuth RecipientAuth { get; set; }
            public bool IsLinkedToPackageEnvelope { get; set; }
        }
    }
}
