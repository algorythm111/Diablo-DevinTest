using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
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

            var contact = new COMPANY_CONTACT()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                Company = _oracleContext.BS__EMS_COMPANIES.Single(c => c.COMPANYID == companyId),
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

            var contact = new COMPANY_CONTACT()
            {
                ID = _oracleContext.Database.SqlQuery<decimal>("select seq_company_contact.nextval from dual").FirstOrDefault(),
                Company = _oracleContext.BS__EMS_COMPANIES.Single(c => c.COMPANYID == companyId),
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
                IsActive = contact.ISACTIVE == "Y",
                DistributionGroupIds = contact.DistributionGroups.Select(dg => dg.ID).ToList(),
                EquityHolderId = eqtHolder.EQUITYHOLDERID,
                Id = contact.ID
            };
        }
    }
}
