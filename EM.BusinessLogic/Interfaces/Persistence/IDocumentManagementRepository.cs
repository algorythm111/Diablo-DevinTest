using EM.BusinessLogic.Awards.Queries;
using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Queries;
using EM.BusinessLogic.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDocumentManagementRepository
    {
        decimal AddNewLink(EquityHolderLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(ExerciseLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(GrantPackageCodeLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(PlanLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsAwardLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityIssueLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(SeedCapitalIssueLink link, decimal recipientId, decimal userId);
        decimal AddNewLink(StockOptionLink link, decimal recipientId, decimal userId);
        void DeleteLinks(List<int> ids, bool removeAll, int companyId);
        List<PackageLinkRecipientQuery<PlanQuery>> GetLinkedPlanDetails(int companyId, int packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetails(int companyId, int packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsForGrantAcceptancePkg(int companyId, decimal? packageId);
        List<LookupRecipientLinkQuery> GetLinkedGrantPackageCodeDetailsForExerciseAgreementPkg(int companyid, decimal? packageId);
        List<PackageLinkRecipientQuery<PlanQuery>> GetLinkedPlanDetailsForExerciseAgreementPkg(int companyId, decimal? packageId);
        LookupRecipientLinkQuery GetPackageLinkedDistributionGroup(int companyId, int packageId);
        decimal AddNewPackage(DistributionPackage package, decimal userId);
        decimal AddNewPackage(ExerciseAgreementPackage package, decimal? exercisePackageCodeId, decimal userId);
        decimal AddNewPackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId);
        decimal AddNewPackage(SecurityCertificatePackage package, decimal userId);
        decimal AddNewPackage(SeedCapitalAcceptancePackage package, decimal userId);
        decimal AddNewPackage(SignaturePackage package, decimal userId);
        decimal UpdatePackage(DistributionPackage package, decimal userId);
        decimal UpdatePackage(ExerciseAgreementPackage package, decimal? exercisePackageCodeId, decimal userId);
        decimal UpdatePackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId);
        decimal UpdatePackage(SecurityCertificatePackage package, decimal userId);
        decimal UpdatePackage(SignaturePackage package, decimal userId);
        decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal UpdateRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        void DeleteRecipient(int id, bool removeAll, int companyId);
        decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId);
        decimal UpdateDocument(Document document, decimal companyId, decimal packageId, decimal userId);
        void DeleteDocument(int id, int companyId);
        Document AddNewParticipantDocument(Document sourceDoc, decimal companyId, decimal? userId = null, decimal? categoryId = null, bool isPublic = false);
        decimal? GetExercisePackageCodeId(decimal companyId, string value);
        decimal? GetGrantPackageCodeId(decimal companyId, string value);
        IEnumerable<string> GetOtherPackageNames(decimal id, decimal companyId);
        IEnumerable<string> GetPackageNames(decimal companyId);
        IEnumerable<string> GetPackageNames(decimal companyId, decimal id);
        (int totalData, List<T> packages) GetPackages<T>(int companyId, int pageSize, int page,
            IDocumentPackageQueryContainer<T> queryContainer,
            List<Expression<Func<T, bool>>> filters,
            Func<IQueryable<T>, IQueryable<T>> sorter);
        T GetPackage<T>(decimal companyId, decimal id, IDocumentPackageQueryContainer<T> queryContainer);
        void DeletePackage(decimal id, decimal companyId);
        bool PackageExists(decimal id, decimal companyId);
        bool EnvelopeExists(decimal id, decimal companyId);
        bool EnvelopeRecipientExists(decimal recipientId, decimal envelopeId, decimal companyId);
        ISaveResult AddNewEnvelopeEvent(EnvelopeEvent envelopeEvent, decimal? userId, decimal? roleId);
        (int filterCount, List<EnvelopeEvent> envelopeEvents) GetEnvelopeEvents(decimal companyId, decimal envelopeId, Func<IQueryable<EnvelopeEvent>, IQueryable<EnvelopeEvent>> sortAndFilter, int page, int pageSize);
        ISaveResult SaveTransaction(Func<List<decimal>> work);
        Task<ISaveResult> SaveTransaction(Func<Task<List<decimal>>> work);
        (Envelope Envelope, decimal? CompanyId) GetEnvelope(string externalId);
        void UpdateEnvelopeStatus(decimal id, decimal companyId, EnvelopeStatus status);
        void UpdateEnvelopeRecipientStatus(decimal id, decimal companyId, RecipientStatus status);
        IEnumerable<EnvelopeRecipient> GetEnvelopeRecipients(decimal envelopeId);
        IEnumerable<EnvelopeDocument> GetEnvelopeDocuments(decimal envelopeId, decimal companyId);
        (int filterCount, List<T> envelopes) GetPackageLinkedEquityHolders<T>(int companyId,
                    int packageId,
                    Expression<Func<LinkedEquityHolderRecipientQuery, T>> equityHolderSelector,
                    Func<IQueryable<LinkedEquityHolderRecipientQuery>, IQueryable<LinkedEquityHolderRecipientQuery>> sortAndFilter,
                   int page,
                   int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedAwards<T>(int companyId,
            int packageId,
            Expression<Func<LinkedAwardRecipientQuery, T>> selector,
            Func<IQueryable<LinkedAwardRecipientQuery>, IQueryable<LinkedAwardRecipientQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedPlanEnvelopes<T>(int companyId,
            int packageId,
            Expression<Func<LinkedPlanRecipientQuery, T>> selector,
            Func<IQueryable<LinkedPlanRecipientQuery>, IQueryable<LinkedPlanRecipientQuery>> sortAndFilter,
            int page,
            int pageSize);
        (int filterCount, List<T> envelopes) GetPackageLinkedGrantPackageCodes<T>(int companyId,
            int packageId,
            Expression<Func<LinkedGrantPackageCodeRecipientQuery, T>> selector,
            Func<IQueryable<LinkedGrantPackageCodeRecipientQuery>, IQueryable<LinkedGrantPackageCodeRecipientQuery>> sortAndFilter,
            int page,
            int pageSize);
        List<T> GetPackageRecipients<T>(int companyId,
                    int packageId,
                    int pageSize,
                    int pageNumber,
                    Expression<Func<DyanamicPackageRecipientQuery, T>> dynSelector,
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
        Document GetMergedDocument(DocumentFormat returnFormat, Document document, RecipientLinkType entityType, int? entityId, int companyId, Dictionary<string, string> signatureReplacementTags);
        List<Document> GetDocuments(int companyId, int packageId);
        bool PlanLinkExists(int companyId);
        bool GrantPackageLinkExists(int companyId);
        void UpdateEnvelope(int id, Envelope envelope);
        void UpdateEnvelopeRecipient(int id, EnvelopeRecipient recipient);
        decimal CloneParticipantDocument(decimal docId, decimal companyId, byte[] documentData, string fileName = null, string contentType = null, decimal? userId = null);
        void UpdateParticipantDocument(decimal docId, decimal companyId, byte[] documentData, string fileName = null, string contentType = null, decimal? userId = null);
        void UpdateEnvelopeDocument(int id, EnvelopeDocument envelopeDocument, decimal companyId);
        Expression<Func<GrantQuery, RecipientLinkType, decimal>> GetSharesBalanceSelector(DateTime asofDate);
    }
}
