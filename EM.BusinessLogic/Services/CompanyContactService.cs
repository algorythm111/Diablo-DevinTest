using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.CompanyContacts.Validators;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Interfaces.Validation;
using EM.DTO.Common;
using EM.Utilities;
using NewRelic.Api.Agent;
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
        private readonly IEquityHolderValidationRepository _equityHolderValidationRepository;

        public CompanyContactService(
            ICompanyContactRepository companyContactRepository,
            IEquityHolderValidationRepository equityHolderValidationRepository)
        {
            _companyContactRepository = companyContactRepository;
            _equityHolderValidationRepository = equityHolderValidationRepository;
        }

        [Transaction]
        public async Task<(int filterCount, IList<CompanyContact> pageData)> GetCompanyContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default)
        {
            return await _companyContactRepository.GetCompanyContacts(companyID, pageSize, page, filters, sort, cancellationToken);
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
        public async Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default)
        {
            return await _companyContactRepository.DeleteContact(companyId, companyContactId, cancellationToken);
        }

        [Transaction]
        public async Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default)
        {
            return await _companyContactRepository.GetEquityHolders(companyId, searchTerm, count, cancellationToken);
        }

        [Transaction]
        public async Task<ISaveResult> CreateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            companyContact.Id = default;
            return await PersistCompanyContact(companyContact, companyId, userId, cancellationToken);
        }

        [Transaction]
        public async Task<ISaveResult> UpdateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            return await PersistCompanyContact(companyContact, companyId, userId, cancellationToken);
        }

        [Trace]
        private async Task<ISaveResult> PersistCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken = default)
        {
            companyContact.CompanyId = companyId;

            if (new PhoneNumberUtilProxy().TryFormatNumber(companyContact.Phone, out string phoneNumber))
            {
                companyContact.Phone = phoneNumber;
            }

            var validationResult = new CompanyContactValidator(_equityHolderValidationRepository).Validate(companyContact);
            if (!validationResult.IsValid)
            {
                return validationResult.ToSaveResult();
            }

            if (companyContact.Id == default)
            {
                return await _companyContactRepository.CreateCompanyContact(companyContact, companyId, userId, cancellationToken);
            }
            else
            {
                return await _companyContactRepository.UpdateCompanyContact(companyContact, companyId, userId, cancellationToken);
            }
        }
    }
}