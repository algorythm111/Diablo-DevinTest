using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Transactions.SeedCapital;
using System;
using System.Collections.Generic;

namespace EM.Entities.Repositories.Merge
{
    public class MergeContext
    {
        public MergeContextParams ContextParams { get; private set; }

        public Lazy<Company> Company { get; private set; }
        public Lazy<EquityHolder> EquityHolder { get; private set; }
        public Lazy<IStockOption> StockOption { get; private set; }
        public Lazy<IRestrictedAward> RestrictedAward { get; private set; }
        public Lazy<SeedCapitalIssuance> SeedCapitalIssuance { get; private set; }
        public Lazy<IPackage> Package { get; private set; }
        public Lazy<Dictionary<string, string>> PartnerDictionary { get; private set; }

        private IEquityHolderRepository equityHolderRepository { get; }
        private IAwardRepository awardRepository { get; }
        private ISeedCapitalTransactionRepository seedCapitalTransactionRepository { get; }
        private IPartnerIntegrationRepository partnerIntegrationRepository { get; }

        public MergeContext(
            MergeContextParams mergeContextParams,
            IOracleContext databaseContext,
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository
            )
        {
            this.ContextParams = mergeContextParams;

            this.awardRepository = awardRepository;
            this.equityHolderRepository = equityHolderRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;

            EquityHolder = new Lazy<EquityHolder>(GetEquityHolder);
            PartnerDictionary = new Lazy<Dictionary<string, string>>(GetPartnerDictionary);
            RestrictedAward = new Lazy<IRestrictedAward>(GetRestrictedAward);
            SeedCapitalIssuance = new Lazy<SeedCapitalIssuance>(GetSeedCapitalIssuance);
            StockOption = new Lazy<IStockOption>(GetStockOption);
        }

        private EquityHolder GetEquityHolder()
        {
            var entity = equityHolderRepository.FindById(ContextParams.EquityHoderId, ContextParams.CompanyId, DateTime.Now);
            return entity;
        }

        private IStockOption GetStockOption()
        {
            var entity = awardRepository.GetStockOption(ContextParams.CompanyId, ContextParams.StockOptionId);
            return entity;
        }

        private IRestrictedAward GetRestrictedAward()
        {
            var entity = awardRepository.GetRestrictedAward(ContextParams.CompanyId, ContextParams.RsAwardId);
            return entity;
        }

        private Dictionary<string, string> GetPartnerDictionary()
        {
            var entity = partnerIntegrationRepository.GetPartnerDictionary(ContextParams.PartnerId);
            return entity;
        }

        private SeedCapitalIssuance GetSeedCapitalIssuance()
        {
            var entity = seedCapitalTransactionRepository.Get(
                ContextParams.SeedCapitalIssueId,
                ContextParams.CompanyId,
                new System.Threading.CancellationToken()
            ).Result;
            return entity;
        }
    }
}
