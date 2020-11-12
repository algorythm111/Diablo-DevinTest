using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents;
using EM.DTO.Documents.Envelopes;
using EM.DTO.Documents.PackageLinkDetail;
using EM.DTO.Lookup;
using EM.DTO.Securities;
using EM.DTO.Transactions;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IDocumentManagementService
    {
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
        ISaveResult CreatePackage(DistributionPackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(ExerciseAgreementPackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(CertificateRepresentationPackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(SignaturePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(StandAlonePackage package, decimal userId, decimal companyId);
        ISaveResult DeletePackage(decimal id, decimal companyId);
        ISaveResult DeleteDocument(int id, int companyId);
        (byte[] data, string contentType) GetDocumentPackageDocumentContent(int documentPackageDocumentId, int companyId, RecipientLinkType recipientLinkType, int entityId);
        ISaveResult DeleteRecipient(int id, bool removeAll, int companyId);
        ISaveResult DeleteLinks(List<int> id, bool removeAll, int companyId);
        List<EquityHolderDetailLinkDTO> GetPackageLinkedEquityHolders(int companyId, int packageId);
        List<GrantDetailLinkDTO> GetPackageLinkedGrants(int companyId, int packageId);
        List<PlanDetailLinkDTO> GetPackageLinkedPlans(int companyId, int packageId);
        List<GrantPackageCodeLinkDTO> GetPackageLinkedGrantPackageCodes(int companyId, int packageId);
        DTO.Lookup.LookupValueDTO GetPackageLinkedDistributionGroup(int companyId, int packageId);
        List<SecurityDetailLinkDTO> GetPackageLinkedSecurities(int companyId, int packageId);
        List<SecurityIssueDetailLinkDTO> GetPackageLinkedSecurityIssues(int companyId, int packageId);
        List<LinkedTransactionDetailDTO> GetPackageLinkedTransactions(int companyId, int packageId);
        ISaveResult UpdatePackage(DistributionPackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(ExerciseAgreementPackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(CertificateRepresentationPackage package, decimal userId, decimal companyId);
        PackageDTO GetPackageSummary(int companyId, int packageId);
        PackageDetailDTO GetPackageTemplate(int companyId, int packageId);
        ISaveResult UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(SignaturePackage package, decimal userId, decimal companyId);
        PackageDetailDTO ClonePackage(int packageId, int companyId);
        (List<PackageDTO> pageData, int filterCount) GetPackages(int companyID, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto);
        ISaveResult CreateEnvelopeEvent(decimal envelopeId, EnvelopeEvent envelopeEvent, decimal companyId, decimal? userId = null, decimal? roleId = null);
        (List<EnvelopeEvent> pageData, int totalCount) GetEnvelopeEvents(decimal companyId, decimal envelopeId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedEquityHolderEnvelopeValidations(int companyId, int packageId, int equityHolderId);
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedAwardEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedAwardEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType linkType);
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedPlanEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedPlanEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType linkType);
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedGrantPackageCodeEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedGrantPackageCodeEnvelopeValidations(int companyId, int packageId, int grantId, RecipientLinkType linkType);
        (List<LinkedDistributionGroupEnvelopeDTO> pageData, int totalCount) GetLinkedDistributionGroupEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedDistributionGroupEnvelopeValidations(int companyId, int packageId, int companyContactId);
        (List<LinkedTransactionEnvelopeDTO> pageData, int totalCount) GetLinkedTransactionEnvelopes(int companyId, int id, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedTransactionEnvelopeValidations(int companyId, int packageId, int transactionId, RecipientLinkType linkType);
        (List<LinkedSeedCapitalIssuanceEnvelopeDTO> pageData, int totalCount) GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int companyId, int id, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        List<LinkedEnvelopeValidationDTO> GetLinkedSeedCapitalAcceptanceGrantPackageCodeEnvelopeValidations(int companyId, int packageId, int securityIssuanceId);
        Task<ISaveResult> ReleaseAwardEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantEnvelopeDTO> linkedAwards);
        Task<ISaveResult> ReleaseEquityHolderEnvelopes(int companyID, int userID, int roleId, int packageId, List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolders);
        Task<ISaveResult> ReleasePlanEnvelopes(int companyID, int userID, int roleId, int packageId, List<LinkedPlanEnvelopeDTO> linkedPlans);
        Task<ISaveResult> ReleaseGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantPackageCodeEnvelopeDTO> linkedAwards);
        Task<ISaveResult> ReleaseDistributionGroupEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedDistributionGroupEnvelopeDTO> linkedDistributionGroupEnvelopes);
        Task<ISaveResult> ReleaseTransactionEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedTransactionEnvelopeDTO> linkedTransactionEnvelopes);
        Task<ISaveResult> ReleaseSeedCapitalAcceptanceGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedSeedCapitalIssuanceEnvelopeDTO> linkedEnvelopes);
        Dictionary<string, string> GetVendorReplacementTags(List<IRecipient> recipients);
        bool AuthorizeRequest(IEnumerable<(string digest, string keyName)> digests, string body);
        ISaveResult ProcessEnvelopeRecipientStatus(decimal companyId, decimal envelopeRecipientId, RecipientStatus recipientStatus, decimal? userId, decimal? roleId);
        void ProcessEnvelopeWebhook(string requestBody);
        void ProcessEnvelopeEvents();
        EnvelopeDetailDTO GetEnvelopeDetail(int companyId, int envleopeId);
        List<EnvelopeDocumentDTO> GetEnvelopeDocuments(int companyId, int envelopeId);
        (int count, List<EnvelopeDocumentLibraryDTO> data) GetDocumentLibraryList(int companyId,
            Dictionary<string, List<string>> filters,
            SortDTO sortDTO,
            int page,
            int pageSize);
        List<EnvelopeRecipientDTO> GetEnvelopeRecipients(int companyId, int envelopeId);
        List<EnvelopeEventDTO> GetEnvelopeEvents(int companyId, int envelopeId);
        List<(byte[] data, string fileName, string contentType)> GetDocumentContents(int companyID, List<int> documentIds);
        List<string> ValidatePlanLinks(int companyId, decimal packageId, string packageType, List<LinkedPlanDetailDTO> plans);
        List<string> ValidateGrantPackageCodeLinks(int companyId, decimal packageId, string packageType, List<LookupValueDTO> grantPackageCodes);
        List<string> ValidateSecurityLinks(int companyId, decimal packageId, string packageType, List<SecurityDTO> securities);
        List<string> ValidateSecurityIssueLinks(int companyId, decimal packageId, string packageType, List<SecurityTransactionDTO> securityIssues);
        Task<ISaveResult> ReleaseEnvelopeForExercise(int companyID, int userID, int roleID, int exerciseId);
        ISaveResult VoidEnvelopes(int packageId, List<int> envelopeIds, string userMessage, int companyId, int userID);
    }
}
