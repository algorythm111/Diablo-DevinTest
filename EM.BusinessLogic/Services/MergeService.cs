using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Merge
{
    public class MergeService : IMergeService
    {
        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly IAwardRepository awardRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private readonly ITransactionRepository transactionRepository;
        private readonly ITokenStoreRepository tokenStoreRepository;
        private readonly IDocumentManagementService documentManagementService;
        private readonly ICompanyContactService companyContactService;
        private readonly ICompanyRepository companyRepository;

        public MergeService(
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ITransactionRepository transactionRepository,
            ITokenStoreRepository tokenStoreRepository,
            IDocumentManagementService documentManagementService,
            ICompanyContactService companyContactService,
            ICompanyRepository companyRepository
            )
        {
            this.equityHolderRepository = equityHolderRepository;
            this.awardRepository = awardRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            this.transactionRepository = transactionRepository;
            this.tokenStoreRepository = tokenStoreRepository;
            this.documentManagementService = documentManagementService;
            this.companyContactService = companyContactService;
            this.companyRepository = companyRepository;
        }

        public MergeContext CreateMergeContext()
        {
            return CreateMergeContext(new MergeContextParams());
        }

        public MergeContext CreateMergeContext(MergeContextParams mergeContextParams)
        {
            return new MergeContext(mergeContextParams)
                .Using(equityHolderRepository)
                .Using(awardRepository)
                .Using(seedCapitalTransactionRepository)
                .Using(partnerIntegrationRepository)
                .Using(transactionRepository)
                .Using(tokenStoreRepository)
                .Using(documentManagementService)
                .Using(companyContactService)
                .Using(companyRepository);
        }
    }
}
