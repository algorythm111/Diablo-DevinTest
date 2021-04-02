using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.BusinessLogic.Merge
{
    public class MergeContextFactory
    {
        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly IAwardRepository awardRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private readonly ITransactionRepository transactionRepository;

        public MergeContextFactory(
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            ITransactionRepository transactionRepository
            )
        {
            this.equityHolderRepository = equityHolderRepository;
            this.awardRepository = awardRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            this.transactionRepository = transactionRepository;
        }

        public MergeContext Create(MergeContextParams mergeContextParams)
        {
            return new MergeContext(
                mergeContextParams,
                equityHolderRepository,
                awardRepository,
                seedCapitalTransactionRepository,
                partnerIntegrationRepository,
                transactionRepository
            );
        }
    }
}
