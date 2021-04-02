using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.SeedCapital;
using System;
using System.Collections.Generic;
using System.Threading;

namespace EM.BusinessLogic.Merge
{
    public class MergeContext
    {
        public MergeContextParams ContextParams { get; private set; }

        public Lazy<Company> Company { get; private set; }
        public Lazy<EquityHolder> EquityHolder { get; private set; }
        public Lazy<IAward> Award { get; private set; }
        public Lazy<IStockOption> StockOption { get; private set; }
        public Lazy<OptionExercise> OptionExercise { get; private set; }
        public Lazy<IRestrictedAward> RestrictedAward { get; private set; }
        public Lazy<SeedCapitalIssuance> SeedCapitalIssuance { get; private set; }
        public Lazy<IPackage> Package { get; private set; }
        public Lazy<Dictionary<string, string>> PartnerDictionary { get; private set; }

        private readonly IEquityHolderRepository equityHolderRepository;
        private readonly IAwardRepository awardRepository;
        private readonly ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private readonly IPartnerIntegrationRepository partnerIntegrationRepository;
        private readonly ITransactionRepository transactionRepository;

        public MergeContext(
            MergeContextParams mergeContextParams,
            IEquityHolderRepository equityHolderRepository,
            IAwardRepository awardRepository,
            ISeedCapitalTransactionRepository seedCapitalTransactionRepository,
            IPartnerIntegrationRepository partnerIntegrationRepository,
            ITransactionRepository transactionRepository
            )
        {
            this.ContextParams = mergeContextParams;

            this.awardRepository = awardRepository;
            this.equityHolderRepository = equityHolderRepository;
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            this.transactionRepository = transactionRepository;

            EquityHolder = new Lazy<EquityHolder>(GetEquityHolder);
            PartnerDictionary = new Lazy<Dictionary<string, string>>(GetPartnerDictionary);
            RestrictedAward = new Lazy<IRestrictedAward>(GetRestrictedAward);
            SeedCapitalIssuance = new Lazy<SeedCapitalIssuance>(GetSeedCapitalIssuance);
            StockOption = new Lazy<IStockOption>(GetStockOption);
            OptionExercise = new Lazy<OptionExercise>(GetOptionExercise);
            Award = new Lazy<IAward>(GetAward);
        }

        private int PartnerId
        {
            get
            {
                if (ContextParams.PartnerId.HasValue) return ContextParams.PartnerId.Value;

                throw new Exception("No PartnerId");
            }
        }

        private int RsAwardId
        {
            get
            {
                if (ContextParams.RsAwardId.HasValue) return ContextParams.RsAwardId.Value;

                throw new Exception("No RsAwardId");
            }
        }

        private int StockOptionId
        {
            get
            {
                if (ContextParams.StockOptionId.HasValue) return ContextParams.StockOptionId.Value;
                if (ContextParams.ExerciseId.HasValue) return OptionExercise.Value.AwardId;

                throw new Exception("No StockOptionId");
            }
        }

        private int ExerciseId
        {
            get
            {
                if (ContextParams.ExerciseId.HasValue) return ContextParams.ExerciseId.Value;

                throw new Exception("No ExerciseId");
            }
        }

        private int CompanyId
        {
            get
            {
                if (ContextParams.CompanyId.HasValue) return ContextParams.CompanyId.Value;
                if (ContextParams.EquityHolderId.HasValue) return EquityHolder.Value.CompanyId;
                if (ContextParams.StockOptionId.HasValue) return StockOption.Value.CompanyId;
                if (ContextParams.RsAwardId.HasValue) return RestrictedAward.Value.CompanyId;
                if (ContextParams.SeedCapitalIssueId.HasValue) return SeedCapitalIssuance.Value.CompanyId;
                if (ContextParams.DocumentPackageId.HasValue) return (int)Package.Value.CompanyId;
                if (ContextParams.ExerciseId.HasValue) return OptionExercise.Value.CompanyId;

                throw new Exception("No CompanyId");
            }
        }

        private int EquityHolderId
        {
            get
            {
                if (ContextParams.EquityHolderId.HasValue) return ContextParams.EquityHolderId.Value;
                if (ContextParams.StockOptionId.HasValue) return StockOption.Value.EquityHolder.Id;
                if (ContextParams.RsAwardId.HasValue) return RestrictedAward.Value.EquityHolder.Id;
                if (ContextParams.ExerciseId.HasValue) return OptionExercise.Value.EquityHolderId;
                if (ContextParams.SeedCapitalIssueId.HasValue) return SeedCapitalIssuance.Value.EquityHolderId;

                throw new Exception("No EquityHoderId");
            }
        }

        private int SeedCapitalIssueId
        {
            get
            {
                if (ContextParams.SeedCapitalIssueId.HasValue) return ContextParams.SeedCapitalIssueId.Value;

                throw new Exception("No SeedCapitalIssueId");
            }
        }


        private EquityHolder GetEquityHolder()
        {
            var entity = equityHolderRepository.FindById(EquityHolderId, CompanyId, DateTime.Now);
            return entity;
        }

        private IAward GetAward()
        {
            if (ContextParams.StockOptionId.HasValue)
            {
                return StockOption.Value;
            }

            else if (ContextParams.RsAwardId.HasValue)
            {
                return RestrictedAward.Value;
            }

            return null;
        }

        private IStockOption GetStockOption()
        {
            var entity = awardRepository.GetStockOption(CompanyId, StockOptionId);
            return entity;
        }

        private OptionExercise GetOptionExercise()
        {
            var entity = transactionRepository.GetExercise(CompanyId, ExerciseId);
            return entity;
        }

        private IRestrictedAward GetRestrictedAward()
        {
            var entity = awardRepository.GetRestrictedAward(CompanyId, RsAwardId);
            return entity;
        }

        private Dictionary<string, string> GetPartnerDictionary()
        {
            var entity = partnerIntegrationRepository.GetPartnerDictionary(PartnerId);
            return entity;
        }

        private SeedCapitalIssuance GetSeedCapitalIssuance()
        {
            var entity = seedCapitalTransactionRepository.Get(SeedCapitalIssueId, CompanyId, new CancellationToken()).Result;
            return entity;
        }
    }
}
