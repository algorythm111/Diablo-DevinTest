using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Merge.Abstractions;
using EM.BusinessLogic.Merge.Exceptions;
using EM.BusinessLogic.Merge.Tags;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Companies;
using EM.DTO.Documents;
using EM.DTO.Documents.Envelopes;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace EM.BusinessLogic.Merge
{
    public class MergeContext
    {
        public Lazy<Company> Company { get; private set; }
        public Lazy<CompanyContact> CompanyContact { get; private set; }
        public Lazy<EquityHolder> EquityHolder { get; private set; }
        public Lazy<IAward> Award { get; private set; }
        public Lazy<IStockOption> StockOption { get; private set; }
        public Lazy<VestingTemplate> VestingTemplate { get; private set; }
        public Lazy<OptionExercise> OptionExercise { get; private set; }
        public Lazy<IRestrictedAward> RestrictedAward { get; private set; }
        public Lazy<SecurityTransaction> SecurityTransaction { get; private set; }
        public Lazy<SeedCapitalIssuance> SeedCapitalIssuance { get; private set; }
        public Lazy<PackageDetailDTO> DocumentPackage { get; private set; }
        public Lazy<EnvelopeDetailDTO> DocumentEnvelope { get; private set; }
        public Lazy<List<EnvelopeRecipient>> EnvelopeRecipients { get; private set; }
        public Lazy<Dictionary<string, string>> PartnerDictionary { get; private set; }
        public Lazy<string> CurrencySymbol { get; private set; }

        public ITokenStoreRepository TokenStoreRepository { get; private set; }

        private ICompanyRepository companyRepository;
        private IEquityHolderRepository equityHolderRepository;
        private IAwardRepository awardRepository;
        private ISeedCapitalTransactionRepository seedCapitalTransactionRepository;
        private IPartnerIntegrationRepository partnerIntegrationRepository;
        private ITransactionRepository transactionRepository;
        private ILookupRepository lookupRepository;
        private IDocumentManagementRepository documentManagementRepository;

        private IDocumentManagementService documentManagementService;
        private ICompanyContactService companyContactService;

        private readonly MergeContextParams contextParams;

        internal MergeContext(MergeContextParams mergeContextParams)
        {
            contextParams = mergeContextParams;

            Award = new Lazy<IAward>(GetAward);
            Company = new Lazy<Company>(GetCompany);
            CompanyContact = new Lazy<CompanyContact>(GetCompanyContact);
            DocumentEnvelope = new Lazy<EnvelopeDetailDTO>(GetDocumentEnvelope);
            EnvelopeRecipients = new Lazy<List<EnvelopeRecipient>>(GetEnvelopeRecipients);
            DocumentPackage = new Lazy<PackageDetailDTO>(GetDocumentPackage);
            EquityHolder = new Lazy<EquityHolder>(GetEquityHolder);
            OptionExercise = new Lazy<OptionExercise>(GetOptionExercise);
            PartnerDictionary = new Lazy<Dictionary<string, string>>(GetPartnerDictionary);
            RestrictedAward = new Lazy<IRestrictedAward>(GetRestrictedAward);
            SecurityTransaction = new Lazy<SecurityTransaction>(GetSecurityTransaction);
            SeedCapitalIssuance = new Lazy<SeedCapitalIssuance>(GetSeedCapitalIssuance);
            StockOption = new Lazy<IStockOption>(GetStockOption);
            VestingTemplate = new Lazy<VestingTemplate>(GetVestingTemplate);
            CurrencySymbol = new Lazy<string>(GetCurrencySymbol);
        }

        public IList<MergeTag> CustomTags => new List<MergeTag>(contextParams.MergeTags);

        [Transaction]
        public MergeContext WithPartnerId(int? partnerId)
        {
            contextParams.PartnerId = partnerId;
            return this;
        }

        [Transaction]
        public MergeContext WithPartnerDictionary(Dictionary<string, string> partnerDictionary)
        {
            PartnerDictionary = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(partnerDictionary));
            return this;
        }

        [Transaction]
        public MergeContext WithCompanyId(int? companyId)
        {
            contextParams.CompanyId = companyId;
            return this;
        }

        [Transaction]
        public MergeContext WithCompanyContactId(int? companyContactId)
        {
            contextParams.CompanyContactId = companyContactId;
            return this;
        }

        [Transaction]
        public MergeContext WithEquityHolderId(int? EquityHolderId)
        {
            contextParams.EquityHolderId = EquityHolderId;
            return this;
        }

        [Transaction]
        public MergeContext WithNotificationQueueId(int? notificationQueueId)
        {
            contextParams.NotificationQueueId = notificationQueueId;
            return this;
        }

        [Transaction]
        public MergeContext WithStockOptionId(int? id)
        {
            contextParams.StockOptionId = id;
            return this;
        }

        [Transaction]
        public MergeContext WithRsAwardId(int? id)
        {
            contextParams.RsAwardId = id;
            return this;
        }

        [Transaction]
        public MergeContext WithExerciseId(int? id)
        {
            contextParams.ExerciseId = id;
            return this;
        }

        /// <summary>
        /// AKA SecurityIssueId
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [Transaction]
        public MergeContext WithSecurityTransactionId(int? id)
        {
            contextParams.SecurityTransactionId = id;
            return this;
        }

        [Transaction]
        public MergeContext WithSeedCapitalIssueId(int? id)
        {
            contextParams.SeedCapitalIssueId = id;
            return this;
        }

        [Transaction]
        public MergeContext WithDocumentPackageId(int? id)
        {
            contextParams.DocumentPackageId = id;
            return this;
        }

        [Transaction]
        public MergeContext WithDocumentEnvelopeId(int? id)
        {
            contextParams.DocumentEnvelopeId = id;
            return this;
        }

        [Transaction]
        public MergeContext WithDocumentEnvelopeRecipientId(int? id)
        {
            contextParams.DocumentEnvelopeRecipientId = id;
            return this;
        }

        /// <summary>
        /// Overrides the value of given tag, but only if the value is not null, otherwise does nothing.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        [Transaction]
        public MergeContext Overriding<T>(string value) where T : StringTag
        {
            if (value != null)
            {
                var tag = new OverrideTag<T>(value);
                contextParams.MergeTags.Add(tag);
            }

            return this;
        }

        [Transaction]
        public MergeContext Using(ICompanyRepository companyRepository)
        {
            this.companyRepository = companyRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(ILookupRepository lookupRepository)
        {
            this.lookupRepository = lookupRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(ICompanyContactService companyContactService)
        {
            this.companyContactService = companyContactService;
            return this;
        }

        [Transaction]
        public MergeContext Using(IEquityHolderRepository equityHolderRepository)
        {
            this.equityHolderRepository = equityHolderRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(IAwardRepository awardRepository)
        {
            this.awardRepository = awardRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(ISeedCapitalTransactionRepository seedCapitalTransactionRepository)
        {
            this.seedCapitalTransactionRepository = seedCapitalTransactionRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(IPartnerIntegrationRepository partnerIntegrationRepository)
        {
            this.partnerIntegrationRepository = partnerIntegrationRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(ITransactionRepository transactionRepository)
        {
            this.transactionRepository = transactionRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(IDocumentManagementService documentManagementService)
        {
            this.documentManagementService = documentManagementService;
            return this;
        }

        [Transaction]
        public MergeContext Using(IDocumentManagementRepository documentManagementRepository)
        {
            this.documentManagementRepository = documentManagementRepository;
            return this;
        }

        [Transaction]
        public MergeContext Using(ITokenStoreRepository TokenStoreRepository)
        {
            this.TokenStoreRepository = TokenStoreRepository;
            return this;
        }

        public int PartnerId
        {
            get
            {
                if (contextParams.PartnerId.HasValue) return contextParams.PartnerId.Value;

                throw new MissingContextException("Missing context parameter", nameof(PartnerId));
            }
        }

        public int RsAwardId
        {
            get
            {
                if (contextParams.RsAwardId.HasValue) return contextParams.RsAwardId.Value;

                throw new MissingContextException("Missing context parameter", nameof(RsAwardId));
            }
        }

        public int StockOptionId
        {
            get
            {
                if (contextParams.StockOptionId.HasValue) return contextParams.StockOptionId.Value;
                if (contextParams.ExerciseId.HasValue) return OptionExercise.Value.AwardId;

                throw new MissingContextException("Missing context parameter", nameof(StockOptionId));
            }
        }

        public int VestingTemplateId
        {
            get
            {
                return Award.Value.VestingTemplateId;

                throw new MissingContextException("Missing context parameter", nameof(VestingTemplateId));
            }
        }

        public int ExerciseId
        {
            get
            {
                if (contextParams.ExerciseId.HasValue) return contextParams.ExerciseId.Value;

                throw new MissingContextException("Missing context parameter", nameof(ExerciseId));
            }
        }

        public int SecurityTransactionId
        {
            get
            {
                if (contextParams.SecurityTransactionId.HasValue) return contextParams.SecurityTransactionId.Value;

                throw new MissingContextException("Missing context parameter", nameof(SecurityTransactionId));
            }
        }

        public int NotificationQueueId
        {
            get
            {
                if (contextParams.NotificationQueueId.HasValue) return contextParams.NotificationQueueId.Value;

                throw new MissingContextException("Missing context parameter", nameof(NotificationQueueId));
            }
        }

        public int CompanyId
        {
            get
            {
                if (contextParams.CompanyId.HasValue) return contextParams.CompanyId.Value;
                if (contextParams.EquityHolderId.HasValue && EquityHolder.IsValueCreated) return EquityHolder.Value.CompanyId;
                if (contextParams.StockOptionId.HasValue && StockOption.IsValueCreated) return StockOption.Value.CompanyId;
                if (contextParams.RsAwardId.HasValue && RestrictedAward.IsValueCreated) return RestrictedAward.Value.CompanyId;
                if (contextParams.SeedCapitalIssueId.HasValue && SeedCapitalIssuance.IsValueCreated) return SeedCapitalIssuance.Value.CompanyId;
                if (contextParams.DocumentPackageId.HasValue && DocumentPackage.IsValueCreated) return (int)DocumentPackage.Value.CompanyId;
                if (contextParams.ExerciseId.HasValue && OptionExercise.IsValueCreated) return OptionExercise.Value.CompanyId;
                if (contextParams.CompanyContactId.HasValue && CompanyContact.IsValueCreated) return CompanyContact.Value.CompanyId;

                throw new MissingContextException("Missing context parameter", nameof(CompanyId));
            }
        }

        public int CompanyContactId
        {
            get
            {
                if (contextParams.CompanyContactId.HasValue) return contextParams.CompanyContactId.Value;

                throw new MissingContextException("Missing context parameter", nameof(CompanyContactId));
            }
        }

        public int EquityHolderId
        {
            get
            {
                if (contextParams.EquityHolderId.HasValue) return contextParams.EquityHolderId.Value;
                if (contextParams.StockOptionId.HasValue) return StockOption.Value.EquityHolder.Id;
                if (contextParams.RsAwardId.HasValue) return RestrictedAward.Value.EquityHolder.Id;
                if (contextParams.ExerciseId.HasValue) return OptionExercise.Value.EquityHolderId;
                if (contextParams.SeedCapitalIssueId.HasValue) return SeedCapitalIssuance.Value.EquityHolderId;
                if (contextParams.CompanyContactId.HasValue && CompanyContact.IsValueCreated && CompanyContact.Value.EquityHolderId.HasValue) return CompanyContact.Value.EquityHolderId.Value;

                throw new MissingContextException("Missing context parameter", nameof(EquityHolderId));
            }
        }

        public int SeedCapitalIssueId
        {
            get
            {
                if (contextParams.SeedCapitalIssueId.HasValue) return contextParams.SeedCapitalIssueId.Value;

                throw new MissingContextException("Missing context parameter", nameof(SeedCapitalIssueId));
            }
        }

        public int PackageId
        {
            get
            {
                if (contextParams.DocumentPackageId.HasValue) return contextParams.DocumentPackageId.Value;

                throw new MissingContextException("Missing context parameter", nameof(PackageId));
            }
        }


        public int EnvelopeId
        {
            get
            {
                if (contextParams.DocumentEnvelopeId.HasValue) return contextParams.DocumentEnvelopeId.Value;

                throw new MissingContextException("Missing context parameter", nameof(EnvelopeId));
            }
        }

        public int EnvelopeRecipientId
        {
            get
            {
                if (contextParams.DocumentEnvelopeRecipientId.HasValue) return contextParams.DocumentEnvelopeRecipientId.Value;

                throw new MissingContextException("Missing context parameter", nameof(EnvelopeRecipientId));
            }
        }

        [Trace]
        private Company GetCompany()
        {
            var entity = companyRepository.GetCompanyById(CompanyId);
            ThrowIfNull(entity, CompanyId);
            return entity;
        }

        [Trace]
        private string GetCurrencySymbol()
        {
            var entity = lookupRepository.GetLookupCategoriesByLookupId(/*(int)LookupCategory.CountryCurrency*/21, CompanyId);
            ThrowIfNull(entity, CompanyId);

            var currencySymbol = entity.LookupValues
                .FirstOrDefault(x => x.Value == Company.Value.Currency)
                ?.Description
                ?.Split('|')
                ?.FirstOrDefault();

            return string.IsNullOrWhiteSpace(currencySymbol) ? "$" : currencySymbol;
        }

        [Trace]
        private CompanyContact GetCompanyContact()
        {
            var entity = companyContactService.GetCompanyContact(CompanyId, CompanyContactId).Result;
            ThrowIfNull(entity, CompanyId);
            return entity;
        }

        [Trace]
        private EquityHolder GetEquityHolder()
        {
            var entity = equityHolderRepository.FindById(EquityHolderId, CompanyId, DateTime.Now);
            ThrowIfNull(entity, EquityHolderId);
            return entity;
        }

        [Trace]
        private IAward GetAward()
        {
            if (StockOption.IsValueCreated || contextParams.StockOptionId.HasValue || contextParams.ExerciseId.HasValue)
            {
                return StockOption.Value;
            }

            else if (RestrictedAward.IsValueCreated || contextParams.RsAwardId.HasValue)
            {
                return RestrictedAward.Value;
            }

            throw new MissingContextException($"Missing {nameof(StockOptionId)} or {nameof(RsAwardId)} context parameter");
        }

        [Trace]
        private IStockOption GetStockOption()
        {
            var entity = awardRepository.GetStockOption(CompanyId, StockOptionId);
            ThrowIfNull(entity, StockOptionId);
            return entity;
        }

        [Trace]
        private VestingTemplate GetVestingTemplate()
        {
            var entity = awardRepository.GetVestingTemplateDetail(CompanyId, VestingTemplateId);
            ThrowIfNull(entity, StockOptionId);
            return entity;
        }

        [Trace]
        private OptionExercise GetOptionExercise()
        {
            var entity = transactionRepository.GetExercise(CompanyId, ExerciseId);
            ThrowIfNull(entity, ExerciseId);
            return entity;
        }

        [Trace]
        private SecurityTransaction GetSecurityTransaction()
        {
            var entity = transactionRepository.GetSecurityTransaction(CompanyId, SecurityTransactionId);
            ThrowIfNull(entity, SecurityTransactionId);
            return entity;
        }

        [Trace]
        private IRestrictedAward GetRestrictedAward()
        {
            var entity = awardRepository.GetRestrictedAward(CompanyId, RsAwardId);
            ThrowIfNull(entity, RsAwardId);
            return entity;
        }

        [Trace]
        private Dictionary<string, string> GetPartnerDictionary()
        {
            var entity = partnerIntegrationRepository.GetPartnerDictionary(PartnerId);
            ThrowIfNull(entity, PartnerId);
            return new Dictionary<string, string>(entity, StringComparer.OrdinalIgnoreCase);
        }

        [Trace]
        private SeedCapitalIssuance GetSeedCapitalIssuance()
        {
            var entity = seedCapitalTransactionRepository.Get(SeedCapitalIssueId, CompanyId, new CancellationToken()).Result;
            ThrowIfNull(entity, SeedCapitalIssueId);
            return entity;
        }

        [Trace]
        private PackageDetailDTO GetDocumentPackage()
        {
            var entity = documentManagementService.GetPackageTemplate(CompanyId, PackageId);
            ThrowIfNull(entity, PackageId);
            return entity;
        }

        [Trace]
        private EnvelopeDetailDTO GetDocumentEnvelope()
        {
            var entity = documentManagementService.GetEnvelopeDetail(CompanyId, EnvelopeId);
            ThrowIfNull(entity, EnvelopeId);
            return entity;
        }

        [Trace]
        private List<EnvelopeRecipient> GetEnvelopeRecipients()
        {
            var entity = documentManagementRepository.GetEnvelopeRecipients(EnvelopeId).ToList();
            ThrowIfNull(entity, EnvelopeId);
            return entity;
        }

        [Trace]
        private void ThrowIfNull(BaseEntity entity, int entityId)
        {
            if (entity == null || entity.Id == default)
            {
                var entityName = entity.GetType().Name;
                throw new MissingEntityException("Entity not found", entityName, entityId);
            }
        }

        [Trace]
        private void ThrowIfNull(object entity, int entityId)
        {
            if (entity == null)
            {
                var entityName = entity.GetType().Name;
                throw new MissingEntityException("Entity not found", entityName, entityId);
            }
        }
    }
}
