using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents.Enums;
using EM.Entities.Companies;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using EM.Entities.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Results;
using EM.Entities.Users;
using EM.Utilities;
using EM.Utilities.Extensions;
using LinqKit;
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
        private static readonly LazyEnumLookup<RecipientAuth> _documentAuthLookup = new LazyEnumLookup<RecipientAuth>();

        public CompanyContactRepository(
            IOracleContext oracleContext,
            IEquityHolderQueryFactory equityHolderQueryFactory)
        {
            _oracleContext = oracleContext;
            _equityHolderQueryFactory = equityHolderQueryFactory;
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
                    .Or(x => x.EQUITYHOLDERCODE.ToUpper().Contains(term));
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

            var query = _oracleContext.EMS_EQUITYHOLDERS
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
                    Title = lookupSelector.Invoke(x, LookupCategory.JobTitle, DateTime.Now)
                })
                .Take(count);

            return await query.ToListAsync(cancellationToken);
        }

        [Transaction]
        public ISaveResult DeleteContact(int companyId, int companyContactId)
        {
            var result = new SaveResult();

            var companyContactIdLinks = _oracleContext.DOCUMENT_PACKAGE_RECIPIENTS
                .OfType<DocumentPackageRecipientCompanyContact>()
                .Where(p => p.COMPANY_CONTACT.COMPANYID == companyId && p.COMPANYCONTACTID == companyContactId)
                .Select(p => p.COMPANYCONTACTID)
                .Distinct()
                .Union(_oracleContext.DOCUMENT_PKG_RCPT_LINKS
                .OfType<DocumentPackageRecipientLinkCompanyContact>()
                .Where(l => l.COMPANYCONTACTID == companyContactId)
                .Select(l => l.COMPANYCONTACTID)
                .Distinct())
                .Union(_oracleContext.DOCUMENT_ENVELOPE_RCPT_LINKS
                .Where(e => e.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.CompanyContact && e.ENTITYLINKID == companyContactId)
                .Select(e => e.ENTITYLINKID)
                .Distinct());

            if (companyContactIdLinks.ToList().Any())
            {
                result.Warnings.Add("The contact is linked to a document package or envelope. Deselect the Active flag to disable the record.");
                return result;
            }

            try
            {
                _oracleContext.COMPANY_CONTACT.RemoveRange(_oracleContext.COMPANY_CONTACT.Where(cc => cc.COMPANYID == companyId && cc.ID == companyContactId && !companyContactIdLinks.ToList().Any()));
                _oracleContext.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error during delete operation");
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
                    query = sort.SortDescending ? query.OrderByDescending(c => c.Contact.DistributionGroups.Min(dg => dg.DistGroupLookupValue.VALUE)) : query.OrderBy(c => c.Contact.DistributionGroups.Min(dg => dg.DistGroupLookupValue.VALUE));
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
        public bool ContactExists(int companyId, int equityHolderId)
        {
            var filters = new Dictionary<string, List<string>>()
            {
                {"equityHolderId", new List<string>(){ equityHolderId.ToString() } }
            };
            var (totalCount, _) = GetContacts(companyId, 1, 1, filters, new SortDTO());

            return totalCount > 0;
        }

        [Transaction]
        public ContactInfoCompanyContact UpdateContact(int companyID, UpdateContactInfoContact updateCompanyContact)
        {
            var contact = this.UpdateCommonContact(companyID, updateCompanyContact);
            contact.ContactInfo.CELLPHONE = updateCompanyContact.Phone;
            contact.ContactInfo.EMAILADDRESS = updateCompanyContact.Email;
            contact.ContactInfo.FIRSTNAME = updateCompanyContact.FirstName;
            contact.ContactInfo.LASTNAME = updateCompanyContact.LastName;
            contact.JOBTITLELOOKUPVALUEID = _oracleContext.BS__LOOKUP_VALUES.Where(this.GetJobTitles(companyID)).FirstOrDefault(lv => lv.LOOKUPID == updateCompanyContact.JobTitleId)?.LOOKUPID;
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
            var jobTitleCategoryId = (int)LookupCategory.JobTitle;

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

            IQueryable<CompanyContactQueryEntity> contactQuery = _oracleContext.COMPANY_CONTACT
                .Where(cc => cc.EquityHolder == null && cc.CONTACTINFOID != null && cc.COMPANYID == companyId) // Safety as equityholderid gets nulled out when equity holder is deleted
                .Select(cc => new CompanyContactQueryEntity()
                {
                    Contact = cc,
                    EquityHolder = null,
                    ContactInfo = cc.ContactInfo,

                    FirstName = cc.ContactInfo.FIRSTNAME,
                    LastName = cc.ContactInfo.LASTNAME,
                    CompanyName = cc.COMPANYNAME,
                    JobTitle = cc.JobTitleLookupValue,
                    Email = cc.ContactInfo.EMAILADDRESS,
                    CellPhone = cc.ContactInfo.CELLPHONE,
                    IsActive = cc.ISACTIVE,
                    RecipientAuth = cc.RecipientAuthType,
                    IsLinkedToPackageEnvelope = linkedContactIds.Contains(cc.ID)
                }); ;

            // DEFER (Oracle 19c): Oracle 11 does not support 'APPLY' so have to explicitly use query syntax to
            // structure query to be Oracle 11 friendly.
            IQueryable<CompanyContactQueryEntity> eqhQuery = (from cc in _oracleContext.COMPANY_CONTACT
                                                              join eqh in _oracleContext.EMS_EQUITYHOLDERS on cc.EQUITYHOLDERID equals eqh.EQUITYHOLDERID
                                                              join lc in _oracleContext.EMS_EQUITYHOLDER_LOOKUP_CATEG on cc.EQUITYHOLDERID equals lc.EQUITYHOLDERID into lcGroup
                                                              from lc in lcGroup.Where(x => x.LOOKUPCATEGORYID == jobTitleCategoryId).DefaultIfEmpty()
                                                              join lv in _oracleContext.BS__LOOKUP_VALUES on lc.LOOKUPID equals lv.LOOKUPID into lvGroup
                                                              from lv in lvGroup.DefaultIfEmpty()
                                                              join l in _oracleContext.EMS_EQUITYHOLDER_LOCATIONS on cc.EQUITYHOLDERID equals l.EQUITYHOLDERID into lGroup
                                                              from l in lGroup.DefaultIfEmpty()
                                                              join c in _oracleContext.BS__EMS_COMPANIES on eqh.COMPANYID equals c.COMPANYID
                                                              where cc.COMPANYID == companyId &&
                                                              cc.EQUITYHOLDERID != null && // Safety as equityholderid gets nulled out when equity holder is deleted
                                                              l.LOCATIONTYPECODE == "R" &&
                                                              (l.ASOFDATE == null || l.ASOFDATE == (from l2
                                                                                                    in _oracleContext.EMS_EQUITYHOLDER_LOCATIONS
                                                                                                    where l2.EQUITYHOLDERID == l.EQUITYHOLDERID &&
                                                                                                        l2.LOCATIONTYPECODE == "R" &&
                                                                                                        l2.ASOFDATE < DateTime.Now
                                                                                                    select l2.ASOFDATE)
                                                                                                    .Max()) &&
                                                               (lc.ASOFDATE == null || lc.ASOFDATE == (from lc2
                                                                                                      in _oracleContext.EMS_EQUITYHOLDER_LOOKUP_CATEG
                                                                                                       where lc2.EQUITYHOLDERID == lc.EQUITYHOLDERID &&
                                                                                                         lc2.ASOFDATE < DateTime.Now
                                                                                                       select lc2.ASOFDATE)
                                                                                                      .Max())
                                                              select new CompanyContactQueryEntity()
                                                              {
                                                                  Contact = cc,
                                                                  EquityHolder = eqh,
                                                                  ContactInfo = null,

                                                                  FirstName = eqh.FIRSTNAME,
                                                                  LastName = eqh.LASTNAME,
                                                                  CompanyName = c.COMPANYNAME,
                                                                  JobTitle = lv,
                                                                  Email = eqh.EMAILADDRESS,
                                                                  CellPhone = l.CELLPHONE,
                                                                  IsActive = cc.ISACTIVE,
                                                                  RecipientAuth = cc.RecipientAuthType,
                                                                  IsLinkedToPackageEnvelope = linkedContactIds.Contains(cc.ID)
                                                              });

            IQueryable<CompanyContactQueryEntity> query = contactQuery.Union(eqhQuery);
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
