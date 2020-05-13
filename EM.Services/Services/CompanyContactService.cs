using EM.BusinessLogic.Common;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.Entities.CompanyContacts;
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
    public class CompanyContactService : ICompanyContactService
    {
        private readonly ICompanyContactRepository _companyContactRepository;
        private readonly IEquityHolderRepository _equityHolderRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ILookupRepository _lookupRepository;
        private readonly IContactInfoRepository _contactInfoRepository;

        public CompanyContactService(ICompanyContactRepository companyContactRepository,
            IEquityHolderRepository equityHolderRepository,
            ICompanyRepository companyRepository,
            ILookupRepository lookupRepository,
            IContactInfoRepository contactInfoRepository)
        {
            _companyContactRepository = companyContactRepository;
            _equityHolderRepository = equityHolderRepository;
            _companyRepository = companyRepository;
            _lookupRepository = lookupRepository;
            _contactInfoRepository = contactInfoRepository;
        }

        public ContactDTO CreateContact(int companyId, ContactDTO contactDTO)
        {
            CompanyContact newContact;
            if (contactDTO.EquityHolderId.HasValue && contactDTO.EquityHolderId.Value > 0)
            {
                newContact = _companyContactRepository.CreateCompanyContact(companyId, new CreateEquityHolderCompanyContact()
                {
                    EquityHolderId = contactDTO.EquityHolderId.Value,
                    IsActive = contactDTO.Active,
                    DistributionGroupIds = contactDTO.DistributionGroupIds
                });
            }
            else
            {
                newContact = _companyContactRepository.CreateCompanyContact(companyId, new CreateContactInfoContact()
                {
                    CompanyName = contactDTO.CompanyName,
                    DistributionGroupIds = contactDTO.DistributionGroupIds,
                    Email = contactDTO.Email,
                    IsActive = contactDTO.Active,
                    FirstName = contactDTO.FirstName,
                    JobTitleId = contactDTO.JobTitleId,
                    LastName = contactDTO.LastName,
                    Phone = contactDTO.Phone,
                });
            }


            return this.CreateContactDTO(companyId, newContact);
        }

        public void DeleteContact(int companyId, int companyContactId)
        {
            _companyContactRepository.DeleteContact(companyId, companyContactId);
        }

        public ContactDTO GetContact(int companyId, int id)
        {
            CompanyContact contact = _companyContactRepository.GetContact(companyId, id);
            return this.CreateContactDTO(companyId, contact);
        }

        public (List<ContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort)
        {
            (int totalData, List<CompanyContact> pageData) = _companyContactRepository.GetContacts(companyID, pageSize, page, filters, sort);
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyID);
            return (pageData.Select(c => this.CreateContactDTO(c, companyTitles)).ToList(), totalData);
        }

        public ContactDTO UpdateContact(int companyID, ContactDTO contactDTO)
        {
            CompanyContact contact = _companyContactRepository.GetContact(companyID, (int)contactDTO.Id);
            if (contact == null)
            {
                return null;
            }

            if (contact.EquityHolderId.HasValue)
            {
                contact = _companyContactRepository.UpdateContact(companyID, new UpdateEquityHolderCompanyContact()
                {
                    DistributionGroupIds = contactDTO.DistributionGroupIds,
                    IsActive = contactDTO.Active,
                    Id = (int)contactDTO.Id
                });
            }
            else if (contact.ContactInfoId.HasValue)
            {
                contact = _companyContactRepository.UpdateContact(companyID, new UpdateContactInfoContact()
                {
                    CompanyName = contactDTO.CompanyName,
                    DistributionGroupIds = contactDTO.DistributionGroupIds,
                    Email = contactDTO.Email,
                    IsActive = contactDTO.Active,
                    FirstName = contactDTO.FirstName,
                    JobTitleId = contactDTO.JobTitleId,
                    LastName = contactDTO.LastName,
                    Phone = contactDTO.Phone,
                    Id = (int)contactDTO.Id
                });
            }

            return this.CreateContactDTO(companyID, contact);
        }

        public List<string> ValidateContact(int companyId, ContactDTO contactDTO)
        {
            return validate().ToList();
            IEnumerable<string> validate()
            {
                // If equity holder contact, verify equity holder exists. Everything else is derivied from equity holder.
                if (contactDTO.EquityHolderId.HasValue && contactDTO.EquityHolderId > 0)
                {
                    EquityHolder eqh = _equityHolderRepository.FindById((int)contactDTO.EquityHolderId, companyId, DateTime.Now);
                    if (eqh == null)
                    {
                        yield return "Participant not found.";
                    }
                    yield break;
                }

                // Logical else
                if (string.IsNullOrWhiteSpace(contactDTO.Email))
                {
                    yield return "Email is required.";
                }

                if (string.IsNullOrWhiteSpace(contactDTO.FirstName))
                {
                    yield return "First name is required.";
                }

                if (string.IsNullOrWhiteSpace(contactDTO.LastName))
                {
                    yield return "Last name is required.";
                }
            }
        }

        private ContactDTO CreateContactDTO(int companyId, CompanyContact companyContact)
        {
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyId);
            return this.CreateContactDTO(companyContact, companyTitles);
        }

        private ContactDTO CreateContactDTO(CompanyContact companyContact, LookupCategoryDomain companyTitles)
        {
            if (companyContact.EquityHolderId.HasValue)
            {
                EquityHolder equityHolder = _equityHolderRepository.FindById((int)companyContact.EquityHolderId.Value, companyContact.CompanyId, DateTime.Now);
                return new ContactDTO()
                {
                    Active = companyContact.IsActive,
                    CompanyName = _companyRepository.GetCompanyById(equityHolder.CompanyId).CompanyName,
                    DistributionGroupIds = companyContact.DistributionGroupIds,
                    Email = equityHolder.EmailAddress,
                    EquityHolderId = equityHolder.Id,
                    EquityHolderCode = equityHolder.EquityHolderCode,
                    FirstName = equityHolder.FirstName,
                    Id = companyContact.Id,
                    JobTitleId = companyTitles.LookupValues.FirstOrDefault(lv => lv.Value == equityHolder.EquityHolderCompanyInfo.Title)?.Id,
                    LastName = equityHolder.LastName,
                    Phone = _equityHolderRepository.GetEquityHolderCell((int)companyContact.EquityHolderId.Value, DateTime.Now),
                    DisplayName = $"{equityHolder.LastName}, { equityHolder.FirstName }",
                    LastModifiedDate = companyContact.LastModifiedDate
                };
            }
            else
            {
                ContactInfo contactInfo = _contactInfoRepository.GetContactInfo(companyContact.ContactInfoId);
                return new ContactDTO()
                {
                    Id = companyContact.Id,
                    Active = companyContact.IsActive,
                    DistributionGroupIds = companyContact.DistributionGroupIds,
                    CompanyName = companyContact.CompanyName,
                    Email = contactInfo.Email,
                    EquityHolderId = null,
                    EquityHolderCode = null,
                    FirstName = contactInfo.FirstName,
                    JobTitleId = companyContact.JobTitleId,
                    LastName = contactInfo.LastName,
                    Phone = contactInfo.CellPhone,
                    DisplayName = $"{contactInfo.LastName}, {contactInfo.FirstName}",
                    LastModifiedDate = companyContact.LastModifiedDate
                };
            }
        }
    }
}