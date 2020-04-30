using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Companies;
using EM.Services.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EM.Services.Services
{
    /// <summary>
    /// Manage company contacts
    /// </summary>
    public class ContactService : IContactService
    {
        private readonly ICompanyContactRepository _companyContactRepository;

        public ContactService(ICompanyContactRepository companyContactRepository)
        {
            _companyContactRepository = companyContactRepository;
        }

        public ContactDTO CreateContact(ContactDTO contactDTO)
        {
            return contactDTO;
        }
    }
}