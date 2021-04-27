using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Merge
{
    public class MergeService : IMergeService
    {
        private readonly IAwardRepository awardRepository;
        private readonly ICompanyContactService companyContactService;
        private readonly ICompanyRepository companyRepository;
        private readonly IDocumentManagementRepository documentManagementRepository;
        private readonly IDocumentManagementService documentManagementService;
        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly ILookupRepository lookupRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private readonly ITokenStoreRepository tokenStoreRepository;
        private readonly ITransactionRepository transactionRepository;

        public MergeService(
            IAwardRepository awardRepository,
            ICompanyContactService companyContactService,
            ICompanyRepository companyRepository,
            IDocumentManagementRepository documentManagementRepository,
            IDocumentManagementService documentManagementService,
            IEquityHolderRepository equityHolderRepository,
            ILookupRepository lookupRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ITokenStoreRepository tokenStoreRepository,
            ITransactionRepository transactionRepository
            )
        {
            this.awardRepository = awardRepository;
            this.companyContactService = companyContactService;
            this.companyRepository = companyRepository;
            this.documentManagementRepository = documentManagementRepository;
            this.documentManagementService = documentManagementService;
            this.equityHolderRepository = equityHolderRepository;
            this.lookupRepository = lookupRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            this.tokenStoreRepository = tokenStoreRepository;
            this.transactionRepository = transactionRepository;
        }

        public MergeContext CreateMergeContext()
        {
            return CreateMergeContext(new MergeContextParams());
        }

        public MergeContext CreateMergeContext(MergeContextParams mergeContextParams)
        {
            return new MergeContext(mergeContextParams)
                .Using(awardRepository)
                .Using(companyContactService)
                .Using(companyRepository)
                .Using(documentManagementRepository)
                .Using(documentManagementService)
                .Using(equityHolderRepository)
                .Using(lookupRepository)
                .Using(partnerIntegrationRepository)
                .Using(seedCapitalTransactionRepository)
                .Using(tokenStoreRepository)
                .Using(transactionRepository);
        }
    }
}
