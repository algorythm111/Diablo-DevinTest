using EM.BusinessLogic.Common;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class ContactInfoRepository : IContactInfoRepository
    {
        private readonly IOracleContext _oracleContext;

        public ContactInfoRepository(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        public ContactInfo GetContactInfo(decimal? contactInfoId)
        {
            BS__EMS_CONTACT_INFO entity = _oracleContext.BS__EMS_CONTACT_INFO.Single(ci => ci.CONTACTINFOID == contactInfoId);
            return new ContactInfo()
            {
                Address = new Address()
                {
                    AddressLine1 = entity.ADDRESSLINE1,
                    AddressLine2 = entity.ADDRESSLINE2,
                    City = entity.CITY,
                    Country = entity.COUNTRY,
                },
                CellPhone = entity.CELLPHONE,
                CompanyId = (int)entity.COMPANYID.GetValueOrDefault(),
                Email = entity.EMAILADDRESS,
                FaxPhone = entity.FAXPHONE,
                FirstName = entity.FIRSTNAME,
                HomePhone = entity.HOMEPHONE,
                Id =(int) entity.CONTACTINFOID,
                LastName = entity.LASTNAME,
                MiddleInitial = entity.MIDDLEINITIAL,
                OfficePhone = entity.OFFICEPHONE,
                ProfessionalDesignation = entity.PROFESSIONALDESIGNATION,
                Title = entity.TITLE
            };
        }
    }
}
