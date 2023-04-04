using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.CompanyContacts.Validators;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Common;
using EM.DTO.Companies;
using EM.DTO.Documents.Enums;
using EM.Utilities;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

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
        private static readonly LazyEnumNameLookup<RecipientAuth> _docAuthTypes = new LazyEnumNameLookup<RecipientAuth>();

        public CompanyContactService(
            ICompanyContactRepository companyContactRepository,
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

        [Transaction]
        public async Task<ISaveResult> CreateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            if (new PhoneNumberUtilProxy().TryFormatNumber(companyContact.Phone, out string phoneNumber))
            {
                companyContact.Phone = phoneNumber;
            }

            var validations = new CompanyContactValidator(_companyContactRepository).Validate(companyContact);
            if (!validations.IsValid)
            {
                return validations.ToSaveResult();
            }

            return await _companyContactRepository.CreateCompanyContact(companyContact, companyId, userId, cancellationToken);
        }

        [Transaction]
        public async Task<ISaveResult> UpdateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            if (new PhoneNumberUtilProxy().TryFormatNumber(companyContact.Phone, out string phoneNumber))
            {
                companyContact.Phone = phoneNumber;
            }

            var validations = new CompanyContactValidator(_companyContactRepository).Validate(companyContact);
            if (!validations.IsValid)
            {
                return validations.ToSaveResult();
            }

            return await _companyContactRepository.UpdateCompanyContact(companyContact, companyId, userId, cancellationToken);
        }

        [Transaction]
        public async Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default)
        {
            return await _companyContactRepository.GetEquityHolders(companyId, searchTerm, count, cancellationToken);
        }

        [Transaction]
        public async Task<CompanyContact> GetCompanyContact(int companyId, int id, CancellationToken cancellationToken = default)
        {
            var filters = new Dictionary<string, List<string>>
            {
                { "id", new List<string>() { id.ToString() } }
            };
            var (_, pageData) = await GetCompanyContacts
                (companyId, 1, 1, filters, null, cancellationToken);

            var contact = pageData?.FirstOrDefault();
            return contact;
        }

        [Transaction]
        public async Task<(int filterCount, IList<CompanyContact> pageData)> GetCompanyContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default)
        {
            return await _companyContactRepository.GetCompanyContacts(companyID, pageSize, page, filters, sort, cancellationToken);
        }

        [Transaction]
        public async Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default)
        {
            return await _companyContactRepository.DeleteContact(companyId, companyContactId, cancellationToken);
        }
    }
}