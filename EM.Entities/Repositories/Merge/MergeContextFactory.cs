using EM.BusinessLogic.Interfaces.Persistence;

namespace EM.Entities.Repositories.Merge
{
    public class MergeContextFactory
    {
        private readonly IOracleContext databaseContext;
        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly IAwardRepository awardRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;

        public MergeContextFactory(
            IOracleContext databaseContext,
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository
            )
        {
            this.databaseContext = databaseContext;
            this.equityHolderRepository = equityHolderRepository;
            this.awardRepository = awardRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
        }

        public MergeContext Create(MergeContextParams mergeContextParams)
        {
            return new MergeContext(
                mergeContextParams,
                databaseContext,
                equityHolderRepository,
                awardRepository,
                seedCapitalTransactionRepository,
                partnerIntegrationRepository
            );
        }
    }
}
