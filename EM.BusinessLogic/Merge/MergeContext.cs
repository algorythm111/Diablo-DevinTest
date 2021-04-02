using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Merge.Tags;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Documents;
using EM.DTO.Documents.Envelopes;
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
        public Lazy<PackageDetailDTO> DocumentPackage { get; private set; }
        public Lazy<EnvelopeDetailDTO> DocumentEnvelope { get; private set; }
        public Lazy<List<EnvelopeRecipientDTO>> DocumentEnvelopeRecipients { get; private set; }
        public Lazy<Dictionary<string, string>> PartnerDictionary { get; private set; }

        public ITokenStoreRepository TokenStoreRepository { get; private set; }

        private ICompanyRepository companyRepository;
        private IEquityHolderRepository equityHolderRepository;
        private IAwardRepository awardRepository;
        private ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private IPartnerIntegrationRepository partnerIntegrationRepository;
        private ITransactionRepository transactionRepository;
        private IDocumentManagementService documentManagementService;

        internal MergeContext(MergeContextParams mergeContextParams)
        {
            ContextParams = mergeContextParams;

            Award = new Lazy<IAward>(GetAward);
            Company = new Lazy<Company>(GetCompany);
            DocumentEnvelope = new Lazy<EnvelopeDetailDTO>(GetDocumentEnvelope);
            DocumentEnvelopeRecipients = new Lazy<List<EnvelopeRecipientDTO>>(GetEnvelopeRecipients);
            DocumentPackage = new Lazy<PackageDetailDTO>(GetDocumentPackage);
            EquityHolder = new Lazy<EquityHolder>(GetEquityHolder);
            OptionExercise = new Lazy<OptionExercise>(GetOptionExercise);
            PartnerDictionary = new Lazy<Dictionary<string, string>>(GetPartnerDictionary);
            RestrictedAward = new Lazy<IRestrictedAward>(GetRestrictedAward);
            SeedCapitalIssuance = new Lazy<SeedCapitalIssuance>(GetSeedCapitalIssuance);
            StockOption = new Lazy<IStockOption>(GetStockOption);
        }

        public MergeContext WithPartnerId(int? partnerId)
        {
            ContextParams.PartnerId = partnerId;
            return this;
        }

        public MergeContext WithCompanyId(int? companyId)
        {
            ContextParams.CompanyId = companyId;
            return this;
        }

        public MergeContext WithEquityHolderId(int? EquityHolderId)
        {
            ContextParams.EquityHolderId = EquityHolderId;
            return this;
        }

        public MergeContext WithNotificationQueueId(int? notificationQueueId)
        {
            ContextParams.NotificationQueueId = notificationQueueId;
            return this;
        }

        public MergeContext WithStockOptionId(int? id)
        {
            ContextParams.StockOptionId = id;
            return this;
        }

        public MergeContext WithRsAwardId(int? id)
        {
            ContextParams.RsAwardId = id;
            return this;
        }

        public MergeContext WithExerciseId(int? id)
        {
            ContextParams.ExerciseId = id;
            return this;
        }

        public MergeContext WithSecurityIssueId(int? id)
        {
            ContextParams.SecurityIssueId = id;
            return this;
        }

        public MergeContext WithSeedCapitalIssueId(int? id)
        {
            ContextParams.SeedCapitalIssueId = id;
            return this;
        }

        public MergeContext WithDocumentPackageId(int? id)
        {
            ContextParams.DocumentPackageId = id;
            return this;
        }

        public MergeContext WithDocumentEnvelopeId(int? id)
        {
            ContextParams.DocumentPackageId = id;
            return this;
        }

        public MergeContext WithDocumentEnvelopeRecipientId(int? id)
        {
            ContextParams.DocumentEnvelopeRecipientId = id;
            return this;
        }

        /// <summary>
        /// <example>Example: .WithTag("email@example.com", "EmailAddress", "Email")</example>
        /// </summary>
        /// <param name="value"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public MergeContext UsingTag(string value, params string[] keys)
        {
            ContextParams.MergeTags.Add(new DummyTag(value, keys));
            return this;
        }

        public MergeContext Using(ICompanyRepository companyRepository)
        {
            this.companyRepository = companyRepository;
            return this;
        }

        public MergeContext Using(IEquityHolderRepository equityHolderRepository)
        {
            this.equityHolderRepository = equityHolderRepository;
            return this;
        }

        public MergeContext Using(IAwardRepository awardRepository)
        {
            this.awardRepository = awardRepository;
            return this;
        }

        public MergeContext Using(ISeedCapitalTransactionRepository seedCapitalTransactionRepository)
        {
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            return this;
        }

        public MergeContext Using(IPartnerIntegrationRepository partnerIntegrationRepository)
        {
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            return this;
        }

        public MergeContext Using(ITransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
            return this;
        }

        public MergeContext Using(IDocumentManagementService documentManagementService)
        {
            this.documentManagementService = documentManagementService;
            return this;
        }

        public MergeContext Using(ITokenStoreRepository TokenStoreRepository)
        {
            this.TokenStoreRepository = TokenStoreRepository;
            return this;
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
                if (ContextParams.DocumentPackageId.HasValue) return (int)DocumentPackage.Value.CompanyId;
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

        private int PackageId
        {
            get
            {
                if (ContextParams.DocumentPackageId.HasValue) return ContextParams.DocumentPackageId.Value;

                throw new Exception("No DocumentPackageId");
            }
        }


        private int DocumentEnvelopeId
        {
            get
            {
                if (ContextParams.DocumentEnvelopeId.HasValue) return ContextParams.DocumentEnvelopeId.Value;

                throw new Exception("No DocumentEnvelopeId");
            }
        }

        private Company GetCompany()
        {
            var entity = companyRepository.GetCompanyById(CompanyId);
            return entity;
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
            return new Dictionary<string, string>(entity, StringComparer.OrdinalIgnoreCase);
        }

        private SeedCapitalIssuance GetSeedCapitalIssuance()
        {
            var entity = seedCapitalTransactionRepository.Get(SeedCapitalIssueId, CompanyId, new CancellationToken()).Result;
            return entity;
        }

        private PackageDetailDTO GetDocumentPackage()
        {
            var entity = documentManagementService.GetPackageTemplate(CompanyId, PackageId);
            return entity;
        }

        private EnvelopeDetailDTO GetDocumentEnvelope()
        {
            var entity = documentManagementService.GetEnvelopeDetail(CompanyId, DocumentEnvelopeId);
            return entity;
        }

        private List<EnvelopeRecipientDTO> GetEnvelopeRecipients()
        {
            var entity = documentManagementService.GetEnvelopeRecipients(CompanyId, DocumentEnvelopeId);
            return entity;
        }

        public static MergeContext Create()
        {
            return new MergeContext(new MergeContextParams());
        }
    }
}
