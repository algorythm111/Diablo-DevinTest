using System.Collections.Generic;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Validation
{
    public class CompanyValidationRepository : SessionInfoRepository, ICompanyValidationRepository
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IDocumentManagementRepository _documentManagementRepository;

        public CompanyValidationRepository(IOracleContext dbContext, ICompanyRepository companyRepository, IDocumentManagementRepository documentManagementRepository) : base(dbContext)
        {
            _companyRepository = companyRepository;
            _documentManagementRepository = documentManagementRepository;
        }

        [Transaction]
        public bool IsGrantPackageLinked(int companyId)
        {
            return _documentManagementRepository.GrantPackageLinkExists(companyId);
        }

        [Transaction]
        public bool IsPlanLinked(int companyId)
        {
            return _documentManagementRepository.PlanLinkExists(companyId);
        }

        [Transaction]
        public bool IsExerciseAgreementTypeChanged(int companyId, string exerciseAgreementType)
        {
            return _companyRepository.IsExerciseAgreementTypeChanged(companyId, exerciseAgreementType);
        }

        [Transaction]
        public string GetBaselineCurrencySymbol(int companyId, string countryCode)
        {
            _companyRepository.GetCurrencySymbols(companyId).TryGetValue(countryCode.ToUpperInvariant(), out var symbol);
            return symbol;
        }

        [Transaction]
        public ISet<string> GetCurrencySymbolsInUse(int companyId)
        {
            return _companyRepository.GetCurrencySymbolsInUse(companyId);
        }

        [Transaction]
        public string CanDeselectMultiCurrency(int companyId, string isoSymbol = "")
        {
            return _companyRepository.CanDeselectMultiCurrency(companyId, isoSymbol);
        }
    }
}
