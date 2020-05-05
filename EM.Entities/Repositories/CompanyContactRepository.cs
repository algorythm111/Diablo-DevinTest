using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Companies;
using EM.Entities.CompanyContacts;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CompanyContactRepository : ICompanyContactRepository
    {
        private readonly IOracleContext _oracleContext;

        public CompanyContactRepository(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        public CompanyContact CreateCompanyContact(int companyId, CreateContactInfoContact companyContact)
        {
            var dgValues = _oracleContext.BS__LOOKUP_VALUES.Where(v => companyContact.DistributionGroupIds.Contains(v.LOOKUPID)).ToList();
            BS__LOOKUP_VALUE jobTitle = _oracleContext.BS__LOOKUP_VALUES.FirstOrDefault(lv => lv.LOOKUPID == companyContact.JobTitleId);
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
                ISACTIVE = companyContact.IsActive ? "Y" : "N"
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

            return new CompanyContact()
            {
                CompanyId = (int)company.COMPANYID,
                CompanyName = contact.COMPANYNAME,
                ContactInfoId = contact.ContactInfo.CONTACTINFOID,
                IsActive = contact.ISACTIVE == "Y",
                DistributionGroupIds = contact.DistributionGroups.Select(dg => dg.DistGroupLookupValue.LOOKUPID).ToList(),
                Id = contact.ID,
                JobTitleId = contact.JobTitleLookupValue?.LOOKUPID
            };
        }

        public CompanyContact CreateCompanyContact(int companyId, CreateEquityHolderCompanyContact companyContact)
        {
            var dgValues = _oracleContext.BS__LOOKUP_VALUES.Where(v => companyContact.DistributionGroupIds.Contains(v.LOOKUPID)).ToList();
            EMS_EQUITYHOLDER eqtHolder = _oracleContext.EMS_EQUITYHOLDERS.Single(eqh => eqh.EQUITYHOLDERID == companyContact.EquityHolderId);
            BS__EMS_COMPANY company = _oracleContext.BS__EMS_COMPANIES.Single(c => c.COMPANYID == companyId);

            var contact = new COMPANY_CONTACT()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                Company = company,
                ISACTIVE = companyContact.IsActive ? "Y" : "N",
                EquityHolder = eqtHolder,
                EQUITYHOLDERID = eqtHolder.EQUITYHOLDERID,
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

            return new CompanyContact()
            {
                CompanyId = (int)company.COMPANYID,
                IsActive = contact.ISACTIVE == "Y",
                DistributionGroupIds = contact.DistributionGroups.Select(dg => dg.ID).ToList(),
                EquityHolderId = eqtHolder.EQUITYHOLDERID,
                Id = contact.ID
            };
        }

        public List<CompanyContact> GetContacts(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, List<string> sorts)
        {
            var query = this.GetContactsQuery(companyId, filters);

            throw new NotImplementedException();
        }

        public int GetContactsCount(int companyID, Dictionary<string, List<string>> filters)
        {
            throw new NotImplementedException();
        }

        private IQueryable<COMPANY_CONTACT> GetContactsQuery(int companyId, Dictionary<string, List<string>> filters)
        {
            var query = _oracleContext.COMPANY_CONTACT
                .Where(c => c.COMPANYID == companyId)
                 .Select(c => new
                 {
                     FirstName = c.EquityHolder.FIRSTNAME ?? c.ContactInfo.FIRSTNAME,
                     LastName = c.EquityHolder.LASTNAME ?? c.ContactInfo.LASTNAME,
                     CompanyName = c.EquityHolder.BS__EMS_COMPANY.COMPANYNAME ?? c.COMPANYNAME,
                     JobTitle = c.EquityHolder.EMS_EQUITYHOLDER_LOOKUP_CATEG.OrderByDescending(e => e.ASOFDATE).FirstOrDefault(eqh => eqh.ASOFDATE < DateTime.Now).BS__LOOKUP_VALUE.VALUE ?? c.JobTitleLookupValue.VALUE,
                     Email = c.EquityHolder.EMAILADDRESS ?? c.ContactInfo.EMAILADDRESS,
                     Phone = c.EquityHolder.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault(l => l.LOCATIONTYPECODE == "R").CELLPHONE ?? c.ContactInfo.CELLPHONE,
                     DistributionGroups = c.DistributionGroups,
                     Active = c.ISACTIVE,
                     Contact = c
                 })
            .ToList();

            throw new NotImplementedException();

            //foreach (KeyValuePair<string, List<string>> filter in filters)
            //{
            //    switch (filter.Key)
            //    {
            //        case "FirstName":
            //            query = query.Where(c => filter.Value.Any(v => c.ContactInfo.FIRSTNAME.Contains(v)) || filter.Value.Any(v => c.EquityHolder.FIRSTNAME.Contains(v)));
            //            break;
            //        case "LastName":
            //            query = query.Where(c => filter.Value.Any(v => c.ContactInfo.LASTNAME.Contains(v)) || filter.Value.Any(v => c.EquityHolder.LASTNAME.Contains(v)));
            //            break;
            //        case "CompanyName":
            //            query = query.Where(c => filter.Value.Any(v => c.COMPANYNAME.Contains(v)) || filter.Value.Any(v => c.EquityHolder.BS__EMS_COMPANY.COMPANYNAME.Contains(v)));
            //            break;
            //        case "JobTitle":
            //            List<int> jtValues = filter.Value.Select(v => int.Parse(v)).ToList();
            //            query = query
            //                .GroupJoin(_oracleContext.EMS_EQUITYHOLDER_LOOKUP_CATEG, cc => cc.EQUITYHOLDERID, elg => elg.EQUITYHOLDERID, (cc, elg) => new { Contact = cc, LookupValue = elg.OrderByDescending(e => e.ASOFDATE).FirstOrDefault(e => e.ASOFDATE < DateTime.Now) })
            //                .Where(c => jtValues.Contains((int)c.Contact.JobTitleLookupValue.LOOKUPID) || jtValues.Contains((int)c.LookupValue.BS__LOOKUP_VALUE.LOOKUPID))
            //                .Select(c => c.Contact);
            //            break;
            //        case "Email":
            //            query = query.Where(c => filter.Value.Any(v => c.ContactInfo.EMAILADDRESS.Contains(v)) || filter.Value.Any(v => c.EquityHolder.EMAILADDRESS.Contains(v)));
            //            break;
            //        case "Phone":
            //            query = query.Where(c => filter.Value.Any(v => c.ContactInfo.CELLPHONE.Contains(v)) ||
            //                filter.Value.Any(v => c.EquityHolder.EMS_EQUITYHOLDER_LOCATION.FirstOrDefault(l => l.LOCATIONTYPECODE == "R").CELLPHONE.Contains(v)));
            //            break;
            //        case "DistributionGroup":
            //            List<int> dgValues = filter.Value.Select(v => int.Parse(v)).ToList();
            //            query = query.Where(c => dgValues.Any(v => c.DistributionGroups.Any(dg => v == (int)dg.DISTGROUPLOOKUPVALUEID)));
            //            break;
            //        case "IsActive":
            //            List<bool> actives = filter.Value.Select(v => bool.Parse(v)).ToList();
            //            query = query.Where(c => actives.Contains(c.ISACTIVE == "Y"));
            //            break;
            //    }
            //}

            //return query;
        }
    }
}
