using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.BusinessLogic.Merge
{
    public class MergeContextFactory
    {
        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly IAwardRepository awardRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;

        public MergeContextFactory(
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository
            )
        {
            this.equityHolderRepository = equityHolderRepository;
            this.awardRepository = awardRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
        }

        public MergeContext Create(MergeContextParams mergeContextParams)
        {
            return new MergeContext(
                mergeContextParams,
                equityHolderRepository,
                awardRepository,
                seedCapitalTransactionRepository,
                partnerIntegrationRepository
            );
        }
    }
}
