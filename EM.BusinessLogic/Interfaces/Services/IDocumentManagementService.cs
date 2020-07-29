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
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IDocumentManagementService
    {
        decimal AddNewLink(CompanyContactLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(DistributionGroupLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId);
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
        ISaveResult CreatePackage(ExerciseAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(SecurityCertificatePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(SignaturePackage package, decimal userId, decimal companyId);
        ISaveResult DeletePackage(decimal id, decimal companyId);
        ISaveResult DeleteDocument(int id, int companyId);
        ISaveResult DeleteRecipient(int id, bool removeAll, int companyId);
        ISaveResult DeleteLinks(List<int> id, bool removeAll, int companyId);
        List<EquityHolderDetailLinkDTO> GetPackageLinkedEquityHolders(int companyId, int packageId);
        List<GrantDetailLinkDTO> GetPackageLinkedGrants(int companyId, int packageId);
        List<PlanDetailLinkDTO> GetPackageLinkedPlans(int companyId, int packageId);
        List<GrantPackageCodeLinkDTO> GetPackageLinkedGrantPackageCodes(int companyId, int packageId);
        DTO.Lookup.LookupValueDTO GetPackageLinkedDistributionGroup(int companyId, int packageId);
        ISaveResult UpdatePackage(DistributionPackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(ExerciseAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(GrantAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(SecurityCertificatePackage package, decimal userId, decimal companyId);
        PackageDTO GetPackageSummary(int companyId, int packageId);
        PackageDetailDTO GetPackageTemplate(int companyId, int packageId);
        ISaveResult UpdatePackage(SeedCapitalAcceptancePackage package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(SignaturePackage package, decimal userId, decimal companyId);
        (List<PackageDTO> pageData, int filterCount) GetPackages(int companyID, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto);
        ISaveResult CreateEnvelopeEvent(decimal envelopeId, EnvelopeEvent envelopeEvent, decimal companyId, decimal? userId = null, decimal? roleId = null);
        (List<EnvelopeEvent> pageData, int totalCount) GetEnvelopeEvents(decimal companyId, decimal envelopeId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedEquityHolderEnvelopeDTO> pageData, int totalCount) GetLinkedEquityHoldersEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedGrantEnvelopeDTO> pageData, int totalCount) GetLinkedAwardEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedPlanEnvelopeDTO> pageData, int totalCount) GetLinkedPlanEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        (List<LinkedGrantPackageCodeEnvelopeDTO> pageData, int totalCount) GetLinkedGrantPackageCodeEnvelopes(int companyID, int packageId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sortDTO);
        Task<ISaveResult> ReleaseAwardEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantEnvelopeDTO> linkedAwards);
        Task<ISaveResult> ReleaseEquityHolderEnvelopes(int companyID, int userID, int roleId, int packageId, List<LinkedEquityHolderEnvelopeDTO> linkedEquityHolders);
        Task<ISaveResult> ReleasePlanEnvelopes(int companyID, int userID, int roleId, int packageId, List<LinkedPlanEnvelopeDTO> linkedPlans);
        Task<ISaveResult> ReleaseGrantPackageCodeEnvelopes(int companyId, int userId, int roleId, int packageId, List<LinkedGrantPackageCodeEnvelopeDTO> linkedAwards);
        Dictionary<string, string> GetVendorReplacementTags(List<IRecipient> recipients);
        bool AuthorizeRequest(IEnumerable<(string digest, string keyName)> digests, string body);
        Task ProcessEnvelopeWebhookAsync(string requestBody);
        EnvelopeDetailDTO GetEnvelopeDetail(int companyId, int envleopeId);
        List<EnvelopeDocumentDTO> GetEnvelopeDocuments(int companyID, int envelopeId);
    }
}
