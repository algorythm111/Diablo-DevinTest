using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Notifications.Enums;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Transactions;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDocumentManagementRepository
    {
        Task<IList<SecuritySlice>> GetSecurities(int companyId, CancellationToken cancellationToken = default);
        Task<IList<GrantPackageCode>> GetGrantPackageCodes(int companyId, PackageType packageType, CancellationToken cancellationToken = default);
        Task<IList<PlanSlice>> GetPlans(int companyId, CancellationToken cancellationToken = default);
        Task<(IList<SecurityTransactionSlice> data, int count)> GetSecurityTransactions(
            int companyId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filters,
            SortDTO sortDto,
            CancellationToken cancellationToken = default);
        decimal AddNewLink(BeneficiaryLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(PIURepurchaseLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsEventLink rsEventLink, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId);
        ISaveResult DeleteLinks(List<int> ids, int companyId);
        int DeleteDocumentPackageRecipientLinks(RecipientLinkType recipientLinkType, int entityId, int companyId);
        List<PackageLinkRecipientQuery<PlanQuery>> GetLinkedPlanDetails(int companyId, int packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetails(int companyId, int packageId);
        List<PackageLinkRecipientQuery<Security>> GetLinkedSecurityDetails(int companyId, int packageId);
        List<PackageLinkRecipientQuery<SecurityTransaction>> GetLinkedSecurityIssueDetails(int companyId, int packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsNotInPackageExerciseAgreement(int companyId, decimal? packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsNotInPackageGrantAcceptance(int companyId, decimal? packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsNotInPackageSeedCapital(int companyId, decimal? packageId);
        List<PackageLinkRecipientQuery<PlanQuery>> GetLinkedPlanDetailsNotInPackageExerciseAgreement(int companyId, decimal? packageId);
        List<PackageLinkRecipientQuery<Security>> GetLinkedSecurityDetailsNotInPackageCertificateRepresentation(int companyId, decimal? packageId);
        IReadOnlyCollection<SecurityTransactionSlice> GetSecurityTransactionAttachedToAnotherCertificateRepresentationPackage(List<int> securityIssueIds, decimal? packageId, int companyId);
        LookupRecipientLinkQuery GetPackageLinkedDistributionGroup(int companyId, int packageId);
        Task<IList<LookupRecipientLinkQuery>> GetPackageLinkedBeneficiaries(int companyId, int packageId, CancellationToken cancellationToken);
        decimal AddNewPackage(DistributionPackage package, decimal userId);
        decimal AddNewPackage(ExerciseAgreementPackage package, decimal? exercisePackageCodeId, decimal userId);
        decimal AddNewPackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId);
        decimal AddNewPackage(CertificateRepresentationPackage package, decimal userId);
        decimal AddNewPackage(SeedCapitalAcceptancePackage package, decimal userId);
        decimal AddNewPackage(SignaturePackage package, decimal userId);
        decimal AddNewPackage(StandAlonePackage package, decimal userId);
        decimal UpdatePackage(DistributionPackage package, decimal userId);
        decimal UpdatePackage(ExerciseAgreementPackage package, decimal? exercisePackageCodeId, decimal userId);
        decimal UpdatePackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId);
        decimal UpdatePackage(CertificateRepresentationPackage package, decimal userId);
        decimal UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId);
        decimal UpdatePackage(SignaturePackage package, decimal userId);
        decimal UpdatePackage(StandAlonePackage package, decimal userId);
        decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        ISaveResult DeleteRecipient(int documentPackageRecipientId, int companyId);
        decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId);
        decimal UpdateDocument(Document document, decimal companyId, decimal packageId, decimal userId);
        ISaveResult DeleteDocument(int id, int companyId);
        Document GetDocumentPackageDocument(int documentPackageDocumentId, int companyId);
        Document AddNewParticipantDocument(Document sourceDoc, decimal companyId, decimal? userId = null, decimal? categoryId = null, bool isPublic = false);
        decimal? GetExercisePackageCodeId(decimal companyId, string value);
        decimal? GetGrantPackageCodeId(decimal companyId, string value);
        IEnumerable<string> GetOtherPackageNames(decimal companyId, decimal id);
        IEnumerable<string> GetPackageNames(decimal companyId);
        T GetPackage<T>(decimal companyId, decimal id, IDocumentPackageQueryContainer<T> queryContainer);
        PackageType GetPackageTypeByEnvelopeId(decimal envelopeId);
        ISaveResult DeletePackage(decimal id, decimal companyId);
        bool PackageExists(decimal id, decimal companyId);
        bool EnvelopeExists(decimal id, decimal companyId);
        bool EnvelopeRecipientExists(decimal recipientId, decimal envelopeId, decimal companyId);
        ISaveResult AddNewEnvelopeEvent(EnvelopeEvent envelopeEvent, decimal? userId, decimal? roleId);
        (int filterCount, List<EnvelopeEvent> envelopeEvents) GetEnvelopeEvents(decimal companyId, decimal envelopeId, Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> sortAndFilter, int page, int pageSize);
        List<EnvelopeEvent> GetEnvelopeEvents(int companyId, int envelopeId);
        IEnumerable<UnprocessedEnvelopeEvent> LockUnprocessedEnvelopeEvents();
        void UpdateEnvelopeEventStatus(decimal envelopeEventId, EnvelopeEventStatus envelopeEventStatus);
        ISaveResult SaveTransaction(Func<List<decimal>> work);
        (string firstName, string lastName, string loginId) GetUserName(decimal userId, decimal companyId);
        Task<ISaveResult> SaveTransaction(Func<Task<List<decimal>>> work);
        Envelope GetEnvelope(decimal companyId, decimal envelopeId);
        (Envelope Envelope, decimal? CompanyId) GetEnvelope(decimal envelopeId);
        (Envelope Envelope, decimal? CompanyId) GetEnvelope(string externalId);
        void UpdateEnvelopeStatus(decimal id, decimal companyId, EnvelopeStatus status);
        void UpdateEnvelopeRecipientStatus(decimal id, decimal companyId, RecipientStatus status);
        /// <summary>
        /// Get recipients for envelope. To be used when company id is derived from envelope.
        /// </summary>
        /// <param name="envelopeId"></param>
        /// <returns></returns>
        IEnumerable<EnvelopeRecipient> GetEnvelopeRecipients(decimal envelopeId);
        IEnumerable<EnvelopeRecipient> GetEnvelopeRecipientsByRecipientId(decimal companyId, decimal envelopeRecipientId);
        /// <summary>
        /// Get recipients for envelope in company. To be used when envelope id comes from 
        /// external source.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="envelopeId"></param>
        /// <returns></returns>
        List<T> GetEnvelopeRecipients<T>(int companyId, int envelopeId, Expression<Func<PackageEnvelopeRecipientQuery, string, IQueryable<PackageEnvelopeEventQuery>, T>> selector);
        IEnumerable<EnvelopeDocument> GetEnvelopeDocuments(decimal envelopeId, decimal companyId);
        (int filterCount, List<T> envelopes) GetPackageLinkedEquityHolderEnvelopesOld<T>(int companyId,
                    int packageId,
                    Expression<Func<LinkedEquityHolderRecipientEnvelopeQuery, T>> equityHolderSelector,
                    Func<IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>, IQueryable<LinkedEquityHolderRecipientEnvelopeQuery>> sortAndFilter,
                   int page,
                   int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedAwardEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedAwardRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedAwardRecipientEnvelopeQuery>, IQueryable<LinkedAwardRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedPlanEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedPlanRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedPlanRecipientEnvelopeQuery>, IQueryable<LinkedPlanRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedGrantPackageCodeEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedGrantPackageCodeRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>, IQueryable<LinkedGrantPackageCodeRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedDistributionGroupEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedDistributionGroupEnvelopeRecipientQuery, T>> selector,
            Func<IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>, IQueryable<LinkedDistributionGroupEnvelopeRecipientQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetExerciseAcceptancePackageLinkedPlanEnvelopesOld<T>(int companyId,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize,
            int packageId = 0);
        (int filterCount, List<T> envelopes) GetExerciseAcceptancePackageLinkedGrantPackageCodeEnvelopesOld<T>(int companyId,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize,
            int packageId = 0);
        (int filterCount, List<T> envelopes) GetPackageLinkedTransactionEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedTransactionRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedTransactionRecipientEnvelopeQuery>, IQueryable<LinkedTransactionRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld<T>(int companyId,
            int packageId,
            Expression<Func<LinkedSeedCapitalIssueRecipientEnvelopeQuery, T>> selector,
            Func<IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>, IQueryable<LinkedSeedCapitalIssueRecipientEnvelopeQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetLinkedNoneEnvelopesOld<T>(int companyId, int packageId,
            Expression<Func<LinkedPackageRecipientQuery, T>> selector,
            Func<IQueryable<LinkedPackageRecipientQuery>, IQueryable<LinkedPackageRecipientQuery>> sortAndFilter);
        List<T> GetPackageRecipients<T>(int companyId,
                    int packageId,
                    int pageSize,
                    int pageNumber,
                    Expression<Func<DynamicPackageRecipientQuery, T>> dynSelector,
                    Expression<Func<EquityHolderRecipientQuery, T>> eqhSelector,
                    Expression<Func<CompanyContactRecipientQuery, T>> companyContactEquityHolder,
                    Expression<Func<CompanyContactRecipientQuery, T>> ciSelector,
                    Func<IQueryable<T>, IQueryable<T>> filterAndSort);
        PackageRelease CreateRelease(int companyId);
        Envelope CreateEnvelope(int packageId, Envelope envelope, int userId);
        EnvelopeDocument CreateEnvelopeDocument(int companyId, int userId, int envelopeId, EnvelopeDocument envelopeDocument, Document documentData);
        EnvelopeRecipient CreateEnvelopeRecipient(int envelopeId, EnvelopeRecipient envelopeRecipient);
        decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId);

        IDictionary<string, string> GetDatabaseMergeTags(
            int? entityId,
            RecipientLinkType? recipientLinkType,
            DocumentFormat returnFormat,
            int companyId,
            BusinessLogic.Communications.DocumentMergeInfo documentMergeInfo,
            IDictionary<string, string> documentMergeFields);

        Document GetMergedDocument(
            DocumentFormat returnFormat,
            Document sourceDocument,
            RecipientLinkType? entityType,
            int? entityId,
            int companyId,
            IDictionary<string, string> signatureReplacementTags,
            IDictionary<string, string> dbReplacementTags,
            string BeginMarker,
            string EndMarker);

        List<Document> GetDocuments(int companyId, int packageId);
        bool PlanLinkExists(int companyId);
        bool GrantPackageLinkExists(int companyId);
        void UpdateEnvelope(int id, Envelope envelope);
        void UpdateEnvelopeRecipient(int id, EnvelopeRecipient recipient);
        void UpdateSeedCapitalIssuanceStatus(decimal companyId, int entityLink, decimal? userId, int statusCode);
        void UpdateGrantAward(decimal companyId, int entityLinkId, RecipientLinkType recipientLinkType, decimal? userId);
        void UpdateSeedCapitalIssuance(decimal companyId, int value, decimal? userId);
        decimal CloneParticipantDocument(decimal docId, decimal companyId, byte[] documentData, string fileName = null, string contentType = null, decimal? userId = null);
        void UpdateParticipantDocument(decimal docId, decimal companyId, byte[] documentData, string fileName = null, string contentType = null, decimal? userId = null);
        void UpdateEnvelopeDocument(int id, EnvelopeDocument envelopeDocument, decimal companyId);
        bool AnyEnvelopeCompletedNotifications(decimal companyid, decimal envelopeId);
        Expression<Func<GrantQuery, RecipientLinkType, decimal>> GetSharesBalanceSelector(DateTime asofDate);
        T GetEnvelopeDetails<T>(int companyId, int envelopeId, Expression<Func<DocumentPackageQuery, PackageEnvelopeQuery, IQueryable<PackageEnvelopeEventQuery>, IQueryable<PackageEnvelopeRecipientQuery>, string, int, string, T>> selector);
        List<T> GetEnvelopeDocuments<T>(int companyId, int envelopeId, Expression<Func<PackageEnvelopeDocumentQuery, T>> selector);
        List<T> GetCompanyDocuments<T>(int companyId, List<int> documentIds, Expression<Func<PackageEnvelopeDocumentQuery, T>> selector);
        bool EquityholderLinkExists(int companyId, int packageId);
        bool GrantLinksExists(int companyId, int packageId);
        bool PlanLinksExists(int companyId, int packageId);
        bool SeedCapitialLinksExists(int companyId, int packageId);
        bool GrantPackageCodeLinksExists(int companyId, int packageId);
        bool SecurityLinksExists(int companyId, int packageId);
        bool SecurityIssueLinksExists(int companyId, int packageId);
        (int count, List<EnvelopeDocumentLibraryDTO> data) GetEnvelopeDocumentLibraryList(int companyId, Dictionary<string, List<string>> filters, SortDTO sortDTO, int page, int pageSize);
        PackageDTO GetPackage(int companyId, int packageId);
        PackageOptions GetPackageOptions(int companyId);
        (List<PackageDTO> pageData, int filterCount) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDto);
        (int filterCount, List<LinkedEquityHolderEnvelopeDTO> envelopes) GetEquityHolderEnvelopesByEquityHolder(int companyId,
            int packageId,
            int pageSize,
            int page,
            Dictionary<string, List<string>> filter,
            SortDTO sortDto);
        List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidationsByEquityHolder(int companyId, int packageId, int equityHolderId);
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantsEnvelopesByGrant(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) GetLinkedGrantsEnvelopesByPlan(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) GetLinkedGrantsEnvelopesByGrantPackageCode(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedCompanyContactsEnvelopesByDistributionGroup(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopesByTransaction(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalIssueEnvelopesByGrantPackageCodeForSeedCapitalAcceptance(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) GetLinkedNoneEnvelopes(int companyId, int packageId);
        (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionsEnvelopesByGrantPackageCode(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionsEnvelopesByPlan(int companyId, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedGrantEnvelopeValidationsByGrant(int companyId, int packageId, int grantId, RecipientLinkType linkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedGrantEnvelopeValidationsByPlan(int companyId, int packageId, int grantId, RecipientLinkType linkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedGrantEnvelopeValidationsByGrantPackageCode(int companyId, int packageId, int grantId, RecipientLinkType linkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidations(int companyId, int packageId, int companyContactId);
        List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidations(int companyId, int packageId, int transactionId, RecipientLinkType linkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(int companyId, int packageId, int securityIssuanceId);
        List<LinkedEnvelopeValidationDTO> GetLinkedNoneEnvelopeValidations(int companyId, int packageId);
        bool AnyEnvelopeNotificationsOfType(decimal companyid, decimal envelopeId, NotificationTypeCode externalNotificationType, NotificationTypeCode portalNotificationType);
        List<LinkedTransactionEnvelopeDTO> GetEnvelopeForExerciseRelease(int companyId, int exerciseId);
        Task<ISaveResult> AddReleaseSubmission(ReleaseSubmission model, CancellationToken cancellationToken = default);
        ISaveResult SetEnvelopeReleaseQueueStatus(int id, QueueStatus queueStatus);
        ReleaseQueueItem GetFirstEnvelopeReleaseItem();
        ISaveResult DeleteEnvelopeReleaseQueue(int id);
        Task<List<ReleaseQueueItem>> GetEnvelopeReleaseQueue(int? companyId, CancellationToken cancellationToken = default);
        Task<ISaveResult> ResendNotifications(IEnumerable<int> envelopeIds, int companyId, int userId, CancellationToken cancellationToken = default);
    }
}
