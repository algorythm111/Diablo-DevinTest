using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;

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

        public bool IsGrantPackageLinked(int companyId)
        {
            return _documentManagementRepository.GrantPackageLinkExists(companyId);
        }

        public bool IsPlanLinked(int companyId)
        {
            return _documentManagementRepository.PlanLinkExists(companyId);
        }

        public bool IsExerciseAgreementTypeChanged(int companyId, string exerciseAgreementType)
        {
            return _companyRepository.IsExerciseAgreementTypeChanged(companyId, exerciseAgreementType);
        }
    }
}
