using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.DTO.Documents.Envelopes;
using EM.DTO.Documents.PackageLinkDetail;
using EM.DTO.Lookup;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IDocumentManagementService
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
        decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(PIURepurchaseLink piuRepurchaseLink, decimal recipientId, decimal userId);
        decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsEventLink rsEventLink, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId);
        decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        void AttachPackageFiles(IList<Document> documents, HttpFileCollection files);
        ISaveResult CreatePackage(DistributionPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult CreatePackage(ExerciseAgreementPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult CreatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult CreatePackage(CertificateRepresentationPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult CreatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult CreatePackage(SignaturePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult CreatePackage(StandAlonePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult DeletePackage(decimal id, decimal companyId);
        ISaveResult DeleteDocument(int id, int companyId);
        Document GetDocumentPackageDocumentContent(int documentPackageDocumentId, int companyId, RecipientLinkType recipientLinkType, int entityId);
        ISaveResult DeleteRecipient(int id, int companyId);
        ISaveResult DeleteLinks(List<int> id, int companyId);
        List<EquityHolderDetailLinkDTO> GetPackageLinkedEquityHolders(int companyId, int packageId);
        List<GrantDetailLinkDTO> GetPackageLinkedGrants(int companyId, int packageId);
        List<PlanDetailLinkDTO> GetPackageLinkedPlans(int companyId, int packageId);
        List<GrantPackageCodeLinkDTO> GetPackageLinkedGrantPackageCodes(int companyId, int packageId);
        Task<IList<LinkedBeneficiaryDTO>> GetPackageLinkedBeneficiaries(int companyId, int packageId, CancellationToken cancellationToken = default);
        LookupValueDTO GetPackageLinkedDistributionGroup(int companyId, int packageId);
        List<SecurityDetailLinkDTO> GetPackageLinkedSecurities(int companyId, int packageId);
        List<SecurityIssueDetailLinkDTO> GetPackageLinkedSecurityIssues(int companyId, int packageId);
        List<LinkedTransactionDetailDTO> GetPackageLinkedTransactions(int companyId, int packageId);
        ISaveResult UpdatePackage(DistributionPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult UpdatePackage(ExerciseAgreementPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult UpdatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult UpdatePackage(CertificateRepresentationPackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        PackageDTO GetPackageSummary(int companyId, int packageId);
        PackageDetailDTO GetPackageTemplate(int companyId, int packageId);
        ISaveResult UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        ISaveResult UpdatePackage(SignaturePackage package, decimal userId, decimal companyId, ISaveResult saveResult = null);
        PackageDetailDTO ClonePackage(int packageId, int companyId);
        PackageOptions GetPackageOptions(int companyId);
        (List<PackageDTO> pageData, int filterCount) GetPackages(int companyID, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto);
        ISaveResult CreateEnvelopeEvent(decimal envelopeId, EnvelopeEvent envelopeEvent, decimal companyId, decimal? userId = null, decimal? roleId = null);
        (List<EnvelopeEvent> pageData, int totalCount) GetEnvelopeEvents(decimal companyId, decimal envelopeId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopesOld(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidations(int companyId, int packageId, int equityHolderId);

        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedAwardEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedAwardEnvelopesOld(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedAwardEnvelopeValidationsOld(int companyId, int packageId, int grantId, RecipientLinkType linkType);

        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedPlanEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedPlanEnvelopesOld(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedPlanEnvelopeValidationsOld(int companyId, int packageId, int grantId, RecipientLinkType linkType);

        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantPackageCodeEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantPackageCodeEnvelopesOld(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedGrantPackageCodeEnvelopeValidationsOld(int companyId, int packageId, int grantId, RecipientLinkType linkType);

        (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedDistributionGroupEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedDistributionGroupEnvelopesOld(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidationsOld(int companyId, int packageId, int companyContactId);

        (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopes(int companyId, int id, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopesOld(int companyId, int id, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidationsOld(int companyId, int packageId, int transactionId, RecipientLinkType linkType);

        (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int companyId, int id, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopesOld(int companyId, int id, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidationsOld(int companyId, int packageId, int securityIssuanceId);

        (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) GetLinkedNoneEnvelopes(int companyId, int packageId);

        [Obsolete]
        (List<LinkedRecipientEnvelopeDTO> pageData, int totalCount) GetLinkedNoneEnvelopesOld(int companyId, int packageId);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedNoneEnvelopeValidationsOld(int companyId, int packageId);

        Task<ISaveResult> ReleaseAwardEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantEnvelopeDTO> linkedAwards);
        Task<ISaveResult> ReleaseEquityHolderEnvelopes(int companyID, int userID, int roleId, int packageId, List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolders);
        Task<ISaveResult> ReleasePlanEnvelopes(int companyID, int userID, int roleId, int packageId, List<LinkedPlanEnvelopeDTO> linkedPlans);
        Task<ISaveResult> ReleaseGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantPackageCodeEnvelopeDTO> linkedAwards);
        Task<ISaveResult> ReleaseDistributionGroupEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedDistributionGroupEnvelopeDTO> linkedDistributionGroupEnvelopes);
        Task<ISaveResult> ReleaseTransactionEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedTransactionEnvelopeDTO> linkedTransactionEnvelopes);
        Task<ISaveResult> ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedSeedCapitalIssuanceEnvelopeDTO> linkedEnvelopes);
        Task<ISaveResult> ReleaseLinkedNoneEnvelopes(int companyId, int userId, int roleId, int packageId);
        Dictionary<string, string> GetVendorReplacementTags(List<IRecipient> recipients);
        bool AuthorizeRequest(IEnumerable<(string digest, string keyName)> digests, string body);
        ISaveResult ProcessEnvelopeRecipientStatus(decimal companyId, decimal envelopeRecipientId, RecipientStatus recipientStatus, decimal? userId, decimal? roleId);
        void ProcessEnvelopeWebhook(string requestBody);
        void ProcessEnvelopeEvents();
        EnvelopeDetailDTO GetEnvelopeDetail(int companyId, int envleopeId);
        List<EnvelopeDocumentDTO> GetEnvelopeDocuments(int companyId, int envelopeId);
        List<EnvelopeRecipientDTO> GetEnvelopeRecipients(int companyId, int envelopeId);
        List<EnvelopeEventDTO> GetEnvelopeEvents(int companyId, int envelopeId);
        List<(byte[] data, string fileName, string contentType)> GetDocumentContents(int companyID, List<int> documentIds);
        Task<ISaveResult> ReleaseEnvelopeForExercise(int companyID, int userID, int roleID, int exerciseId);
        ISaveResult VoidEnvelopes(int packageId, List<int> envelopeIds, string userMessage, int companyId, int userID);
        (int count, List<EnvelopeDocumentLibraryDTO> data) GetDocumentLibraryList(int companyId, Dictionary<string, List<string>> filters, SortDTO sortDTO, int page, int pageSize);
        List<LinkedEnvelopeValidationDTO> GetLinkedAwardEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType stockOption);

        [Obsolete]
        List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidationsOld(int companyId, int packageId, int equityHolderId);

        List<LinkedEnvelopeValidationDTO> GetLinkedPlanEnvelopeValidations(int companyId, int v, int entityId, RecipientLinkType recipientLinkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedGrantPackageCodeEnvelopeValidations(int companyId, int v, int entityId, RecipientLinkType recipientLinkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidations(int companyId, int v1, int v2);
        List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidations(int companyId, int v, int entityId, RecipientLinkType recipientLinkType);
        List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(int companyId, int v1, int v2);
        List<LinkedEnvelopeValidationDTO> GetLinkedNoneEnvelopeValidations(int companyId, int v);
        ISaveResult EnqueueEnvelopeRelease(ReleaseSubmission releaseSubmission);
        void EnqueuePackageRelease(ReleasePackages model);
        void ProcessEnvelopeReleaseQueue();
        void VoidEnvelopeJob(int envelopeId, string userMessage);
        ISaveResult EnqueueReminderNotifications(IEnumerable<int> envelopeIds, int companyId, int userId);
        void EnqueueReminderNotificationsJob(int envelopeId, int companyId);
        ISaveResult ReleasePackageJob(int packageId, int companyId, int userId, int roleId);
    }
}
