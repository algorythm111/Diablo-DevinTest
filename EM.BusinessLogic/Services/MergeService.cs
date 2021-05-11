using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Merge.Abstractions;
using EM.BusinessLogic.Merge.Tags;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;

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

        [Transaction]
        public MergeContext CreateMergeContext()
        {
            return CreateMergeContext(new MergeContextParams());
        }

        [Transaction]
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

        [Transaction]
        public IList<MergeTagInfo> GetMergeTagInfos()
        {
            var tagType = typeof(MergeTag);
            var tagTypes = tagType.Assembly.GetTypes()
                .Where(x => x.IsVisible && !x.IsAbstract && tagType.IsAssignableFrom(x))
                .Where(x => x.GetConstructors().Any(c => c.GetParameters().FirstOrDefault()?.ParameterType == typeof(MergeContext)))
                .OrderBy(x => x.Name);

            var tagInfos = tagTypes.SelectMany(x =>
            {
                var tagInstance = (MergeTag)Activator.CreateInstance(x, new object[] { null });

                if (tagInstance.Indexed)
                {
                    return tagInstance.IndexRange
                        .GroupBy(i => tagInstance.Keys.Select(k => k + i))
                        .Select(a => new MergeTagInfo(tagInstance.TagGroup, a.Key));
                }

                return new[] { new MergeTagInfo(tagInstance.TagGroup, tagInstance.Keys) };
            });

            var result = tagInfos
                .OrderBy(x => x.Group.GetDescription())
                .ToList();

            return result;
        }

        [Transaction]
        public IList<MergeTagInfo> GetPartnerMergeTagInfos(int partnerId)
        {
            var tag = new PartnerTag(null);
            var dic = partnerIntegrationRepository.GetPartnerDictionary(partnerId);

            var result = dic
                .Select(x => new MergeTagInfo(tag.TagGroup, tag.Keys.Select(k => $"{k}:{x.Key}")))
                .ToList();

            return result;
        }

        [Transaction]
        public IList<MergeTagInfo> GetMergeTagInfos(int companyId)
        {
            var infos = GetMergeTagInfos()
                .Where(x => x.Group != TagGroup.Partner)
                .ToList();

            var partnerIds = partnerIntegrationRepository.GetCompanyPartnerIds(companyId);
            var partnerInfos = partnerIds.SelectMany(x => GetPartnerMergeTagInfos(x));
            infos.AddRange(partnerInfos);

            var result = infos.OrderBy(x => x.Group.GetDescription()).ToList();
            return result;
        }
    }
}
