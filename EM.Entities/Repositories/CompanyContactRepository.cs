using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.CompanyContacts;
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
            var contact = new COMPANY_CONTACT()
            {
                CompanyId = companyId,
                CompanyName = companyContact.CompanyName,
                ContactInfo = new BS__EMS_CONTACT_INFO()
                {
                    EMAILADDRESS = companyContact.Email,
                    FIRSTNAME = companyContact.FirstName,
                    LASTNAME = companyContact.LastName,
                    OFFICEPHONE = companyContact.Phone,
                },
                JobTitleLookupValueId = companyContact.JobTitleId,
                IsActive = companyContact.IsActive
            };

            var dgValues = _oracleContext.BS__LOOKUP_VALUES.Where(v => companyContact.DistributionGroupIds.Contains(v.LOOKUPID)).ToList();

            var distGroups = dgValues.Select(dg => new COMPANY_CONTACT_DISTGROUP()
            {
                CompanyContact = contact,
                DistGroupLookupValue = dg
            }).ToList();

            contact.DistributionGroups = distGroups;

            using (_oracleContext.Database.BeginTransaction())
            {
                _oracleContext.COMPANY_CONTACT.Add(contact);
                _oracleContext.COMPANY_CONTACT_DISTGROUP.AddRange(distGroups);

                _oracleContext.SaveChanges();
            }

            return new CompanyContact()
            {
                CompanyName = contact.CompanyName,
                ContactInfoId = contact.ContactInfo.COMPANYID,
                IsActive = contact.IsActive,
                DistributionGroupIds = contact.DistributionGroups.Select(dg => dg.DistGroupLookupValue.LOOKUPID).ToList(),
                Id = contact.Id,
                JobTitleId = contact.JobTitleLookupValue?.LOOKUPID
            };
        }

        public CompanyContact CreateCompanyContact(int companyId, CreateEquityHolderCompanyContact companyContact)
        {
            throw new NotImplementedException();
        }
    }
}
