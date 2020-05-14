using AutoMapper;
using EM.BusinessLogic.Common;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Companies;
using System;
using System.Collections.Generic;
using System.Linq;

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

        public CompanyContactDTO CreateContact(int companyId, CompanyContactDTO contactDTO)
        {
            ICompanyContact companyContact = Mapper.Map<ICompanyContact>(contactDTO);
            return companyContact.Create(this);
        }

        public CompanyContactDTO CreateContact(EquityHolderCompanyContact companyContact)
        {
            EquityHolderCompanyContact newContact = _companyContactRepository.CreateCompanyContact(companyContact.CompanyId, new CreateEquityHolderCompanyContact()
            {
                EquityHolderId = companyContact.EquityHolderId,
                IsActive = companyContact.IsActive,
                DistributionGroupIds = companyContact.DistributionGroupIds
            });

            return this.CreateContactDTO(newContact);
        }

        public CompanyContactDTO CreateContact(ContactInfoCompanyContact companyContact)
        {
            ContactInfoCompanyContact newContact = _companyContactRepository.CreateCompanyContact(companyContact.CompanyId, new CreateContactInfoContact()
            {
                CompanyName = companyContact.CompanyName,
                DistributionGroupIds = companyContact.DistributionGroupIds,
                Email = companyContact.Email,
                IsActive = companyContact.IsActive,
                FirstName = companyContact.FirstName,
                JobTitleId = companyContact.JobTitleId,
                LastName = companyContact.LastName,
                Phone = companyContact.Phone,
            });

            return this.CreateContactDTO(newContact);
        }

        public CompanyContactDTO GetContact(int companyId, int id)
        {
            ICompanyContact contact = _companyContactRepository.GetContact(companyId, id);
            return contact.ToDto(this);
        }

        public (List<CompanyContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort)
        {
            (int totalData, List<ICompanyContact> pageData) = _companyContactRepository.GetContacts(companyID, pageSize, page, filters, sort);
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyID);
            return (pageData.Select(c => c.ToDto(this, companyTitles)).ToList(), totalData);
        }

        public CompanyContactDTO UpdateContact(int companyID, CompanyContactDTO contactDTO)
        {
            ICompanyContact companyContact = Mapper.Map<ICompanyContact>(contactDTO);
            return companyContact.Update(this);
        }

        public CompanyContactDTO UpdateContact(EquityHolderCompanyContact contact)
        {
            EquityHolderCompanyContact updated = _companyContactRepository.UpdateContact(contact.CompanyId, new UpdateEquityHolderCompanyContact()
            {
                DistributionGroupIds = contact.DistributionGroupIds,
                IsActive = contact.IsActive,
                Id = contact.Id
            });

            return this.CreateContactDTO(updated);
        }

        public CompanyContactDTO UpdateContact(ContactInfoCompanyContact contact)
        {
            ContactInfoCompanyContact updated = _companyContactRepository.UpdateContact(contact.CompanyId, new UpdateContactInfoContact()
            {
                CompanyName = contact.CompanyName,
                DistributionGroupIds = contact.DistributionGroupIds,
                Email = contact.Email,
                IsActive = contact.IsActive,
                FirstName = contact.FirstName,
                JobTitleId = contact.JobTitleId,
                LastName = contact.LastName,
                Phone = contact.Phone,
                Id = contact.Id
            });

            return this.CreateContactDTO(updated);
        }

        public void DeleteContact(int companyId, int companyContactId)
        {
            _companyContactRepository.DeleteContact(companyId, companyContactId);
        }

        public List<string> ValidateContact(int companyId, CompanyContactDTO contactDTO)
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


        private CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact companyContact)
        {
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyContact.CompanyId);
            EquityHolder equityHolder = _equityHolderRepository.FindById(companyContact.EquityHolderId, companyContact.CompanyId, DateTime.Now);
            return new CompanyContactDTO()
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
                Phone = _equityHolderRepository.GetEquityHolderCell((int)companyContact.EquityHolderId, DateTime.Now),
                LastModifiedDate = companyContact.LastModifiedDate
            };
        }

        private CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact companyContact)
        {
            ContactInfo contactInfo = _contactInfoRepository.GetContactInfo(companyContact.ContactInfoId);
            return new CompanyContactDTO()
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
                LastModifiedDate = companyContact.LastModifiedDate
            };
        }

    }
}