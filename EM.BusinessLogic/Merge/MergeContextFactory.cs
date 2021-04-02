using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Merge
{
    public class MergeContextFactory
    {
        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly IAwardRepository awardRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private readonly ITransactionRepository transactionRepository;
        private readonly ITokenStoreRepository tokenStoreRepository;
        private readonly IDocumentManagementService documentManagementService;

        public MergeContextFactory(
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ITransactionRepository transactionRepository,
            ITokenStoreRepository tokenStoreRepository,
            IDocumentManagementService documentManagementService
            )
        {
            this.equityHolderRepository = equityHolderRepository;
            this.awardRepository = awardRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            this.transactionRepository = transactionRepository;
            this.tokenStoreRepository = tokenStoreRepository;
            this.documentManagementService = documentManagementService;
        }

        public MergeContext Create()
        {
            return Create(new MergeContextParams());
        }

        public MergeContext Create(MergeContextParams mergeContextParams)
        {
            return new MergeContext(mergeContextParams)
                .Using(equityHolderRepository)
                .Using(awardRepository)
                .Using(seedCapitalTransactionRepository)
                .Using(partnerIntegrationRepository)
                .Using(transactionRepository)
                .Using(tokenStoreRepository)
                .Using(documentManagementService);
        }
    }
}
