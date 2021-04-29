using EM.BusinessLogic.Common;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.CompanyContacts.Validators;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Documents.Enums;
using EM.Utilities;
using FluentValidation.Results;
using NewRelic.Api.Agent;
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
        private readonly PhoneValidator _phoneValidator;
        private static readonly LazyEnumNameLookup<RecipientAuth> _docAuthTypes = new LazyEnumNameLookup<RecipientAuth>();

        public CompanyContactService(ICompanyContactRepository companyContactRepository,
            IEquityHolderRepository equityHolderRepository,
            ICompanyRepository companyRepository,
            ILookupRepository lookupRepository,
            IContactInfoRepository contactInfoRepository,
            PhoneValidator phoneValidator)
        {
            _companyContactRepository = companyContactRepository;
            _equityHolderRepository = equityHolderRepository;
            _companyRepository = companyRepository;
            _lookupRepository = lookupRepository;
            _contactInfoRepository = contactInfoRepository;
            _phoneValidator = phoneValidator;
        }

        [Transaction]
        public ISaveResultOfT<CompanyContactDTO> CreateContact(EquityHolderCompanyContact companyContact)
        {
            var validations = Validate(companyContact).ToList();
            if (validations.Any())
            {
                return new CompanyContactSaveResult()
                {
                    CreatedIds = null,
                    Errors = null,
                    Messages = validations,
                    RecordsChanged = 0,
                    Value = null,
                    Warnings = null,
                    Successful = false
                };
            }

            EquityHolderCompanyContact newContact = _companyContactRepository.CreateCompanyContact(companyContact.CompanyId, new CreateEquityHolderCompanyContact()
            {
                EquityHolderId = companyContact.EquityHolderId,
                IsActive = companyContact.IsActive,
                DistributionGroupIds = companyContact.DistributionGroupIds,
                AuthType = companyContact.AuthType
            });

            return new CompanyContactSaveResult()
            {
                CreatedIds = new List<int>() { newContact.Id },
                Errors = null,
                Messages = null,
                RecordsChanged = 1,
                Value = this.CreateContactDTO(newContact),
                Warnings = null,
                Successful = true
            };
        }

        [Transaction]
        public ISaveResultOfT<CompanyContactDTO> CreateContact(ContactInfoCompanyContact companyContact)
        {
            if (new PhoneNumberUtilProxy().TryFormatNumber(companyContact.Phone, out string phoneNumber))
            {
                companyContact.Phone = phoneNumber;
            }

            var validations = companyContact.Validate();
            if (!validations.IsValid)
            {
                return CompanyContactSaveResult.Error(validations);
            }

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
                AuthType = companyContact.AuthType
            });

            return new CompanyContactSaveResult()
            {
                CreatedIds = new List<int>() { newContact.Id },
                Errors = null,
                Messages = null,
                RecordsChanged = 1,
                Value = this.CreateContactDTO(newContact),
                Warnings = null,
                Successful = true
            };
        }

        [Transaction]
        public CompanyContactDTO GetContact(int companyId, int id)
        {
            ICompanyContact contact = _companyContactRepository.GetContact(companyId, id);
            return contact.ToDto(this);
        }

        [Transaction]
        public (List<CompanyContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort)
        {
            (int totalData, List<ICompanyContact> pageData) = _companyContactRepository.GetContacts(companyID, pageSize, page, filters, sort);
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyID);
            return (pageData.Select(c => c.ToDto(this, companyTitles)).ToList(), totalData);
        }

        [Transaction]
        public ISaveResultOfT<CompanyContactDTO> UpdateContact(EquityHolderCompanyContact companyContact)
        {
            var validations = this.Validate(companyContact).ToList();
            if (validations.Any())
            {
                return new CompanyContactSaveResult()
                {
                    CreatedIds = null,
                    Errors = null,
                    Messages = validations,
                    RecordsChanged = 0,
                    Value = null,
                    Warnings = null,
                    Successful = false
                };
            }

            EquityHolderCompanyContact updated = _companyContactRepository.UpdateContact(companyContact.CompanyId, new UpdateEquityHolderCompanyContact()
            {
                DistributionGroupIds = companyContact.DistributionGroupIds,
                IsActive = companyContact.IsActive,
                Id = companyContact.Id,
                AuthType = companyContact.AuthType
            });

            return new CompanyContactSaveResult()
            {
                CreatedIds = new List<int>() { updated.Id },
                Errors = null,
                Messages = null,
                RecordsChanged = 1,
                Value = this.CreateContactDTO(updated),
                Warnings = null,
                Successful = true
            };
        }

        [Transaction]
        public ISaveResultOfT<CompanyContactDTO> UpdateContact(ContactInfoCompanyContact companyContact)
        {
            if (new PhoneNumberUtilProxy().TryFormatNumber(companyContact.Phone, out string phoneNumber))
            {
                companyContact.Phone = phoneNumber;
            }

            var validations = companyContact.Validate();
            if (!validations.IsValid)
            {
                return CompanyContactSaveResult.Error(validations);
            }

            ContactInfoCompanyContact updated = _companyContactRepository.UpdateContact(companyContact.CompanyId, new UpdateContactInfoContact()
            {
                CompanyName = companyContact.CompanyName,
                DistributionGroupIds = companyContact.DistributionGroupIds,
                Email = companyContact.Email,
                IsActive = companyContact.IsActive,
                FirstName = companyContact.FirstName,
                JobTitleId = companyContact.JobTitleId,
                LastName = companyContact.LastName,
                Phone = companyContact.Phone,
                Id = companyContact.Id,
                AuthType = companyContact.AuthType
            });

            return new CompanyContactSaveResult()
            {
                CreatedIds = new List<int>() { updated.Id },
                Errors = null,
                Messages = null,
                RecordsChanged = 1,
                Value = this.CreateContactDTO(updated),
                Warnings = null,
                Successful = true
            };
        }

        [Transaction]
        public ISaveResult DeleteContact(int companyId, int companyContactId)
        {
            return _companyContactRepository.DeleteContact(companyId, companyContactId);
        }

        [Transaction]
        public CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact companyContact)
        {
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyContact.CompanyId);
            return this.CreateContactDTO(companyContact, companyTitles);
        }

        [Transaction]
        public CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact companyContact)
        {
            LookupCategoryDomain companyTitles = _lookupRepository.GetJobTitleOptions(companyContact.CompanyId);
            return this.CreateContactDTO(companyContact, companyTitles);
        }

        [Transaction]
        public CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact companyContact, LookupCategoryDomain companyTitles)
        {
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
                LastModifiedDate = companyContact.LastModifiedDate,
                AuthType = _docAuthTypes.Value[companyContact.AuthType],
                IsLinkedToPackageEnvelope = companyContact.IsLinkedToPackageEnvelope
            };
        }

        [Transaction]
        public CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact companyContact, LookupCategoryDomain companyTitles)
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
                LastModifiedDate = companyContact.LastModifiedDate,
                AuthType = _docAuthTypes.Value[companyContact.AuthType],
                IsLinkedToPackageEnvelope = companyContact.IsLinkedToPackageEnvelope
            };
        }

        [Trace]
        private IEnumerable<string> Validate(EquityHolderCompanyContact companyContact)
        {
            // If equity holder contact, verify equity holder exists. Everything else is derivied from equity holder.
            EquityHolder eqh = _equityHolderRepository.FindById(companyContact.EquityHolderId, companyContact.CompanyId, DateTime.Now);
            if (eqh == null)
            {
                yield return "Participant not found.";
            }

            if (_companyContactRepository.ContactExists(companyContact.CompanyId, companyContact.EquityHolderId))
            {
                yield return "Participant may not be linked to multiple company contacts.";
            }

            yield break;
        }

        [Trace]
        private IEnumerable<string> Validate(ContactInfoCompanyContact companyContact)
        {
            if (string.IsNullOrWhiteSpace(companyContact.Email))
            {
                yield return "Email is required.";
            }

            if (string.IsNullOrWhiteSpace(companyContact.FirstName))
            {
                yield return "First name is required.";
            }

            if (string.IsNullOrWhiteSpace(companyContact.LastName))
            {
                yield return "Last name is required.";
            }

            if (!string.IsNullOrWhiteSpace(companyContact.Phone) && !_phoneValidator.Validate(companyContact.Phone).IsValid)
            {
                yield return "Phone number invalid.";
            }

            if (companyContact.AuthType == RecipientAuth.SmsTwoFactor && string.IsNullOrWhiteSpace(companyContact.Phone))
            {
                yield return "Phone number is required when SMS Two-Factor is selected.";
            }

            switch (companyContact.AuthType)
            {
                case RecipientAuth.Portal:
                    yield return "Participant Portal is not a valid selection for contact.";
                    break;
                default:
                    break;
            }
        }

        private class CompanyContactSaveResult : ISaveResultOfT<CompanyContactDTO>
        {
            public CompanyContactDTO Value { get; set; }
            public bool Successful { get; set; }
            public IList<string> Errors { get; set; }
            public IList<string> Messages { get; set; }
            public IList<string> Warnings { get; set; }
            public int RecordsChanged { get; set; }
            public List<int> CreatedIds { get; set; }

            public static CompanyContactSaveResult Error(ValidationResult validationResult)
            {
                return new CompanyContactSaveResult()
                {
                    //TODO find out why errors are stored in Messages property rather than in Error prop.
                    Messages = validationResult.Errors.Select(x => x.ErrorMessage).ToList(),
                    //Errors = validationResult.Errors.Select(x => x.ErrorMessage).ToList(),
                    Successful = false
                };
            }
        }
    }
}