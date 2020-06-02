using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Services;
using EM.DTO.Common;
using EM.DTO.Documents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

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
        decimal AddNewPackage(DistributionPackage package, decimal userId);
        decimal AddNewPackage(ExerciseAcceptancePackage package, decimal? exercisePackageCodeId, decimal userId);
        decimal AddNewPackage(GrantAcceptancePackage package, decimal? grantPackageCodeId, decimal userId);
        decimal AddNewPackage(SecurityCertificatePackage package, decimal userId);
        decimal AddNewPackage(SeedCapitalAcceptancePackage package, decimal userId);
        decimal AddNewPackage(SignaturePackage package, decimal userId);
        decimal AddNewRecipient(CompanyContactRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DistributionGroupRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DynamicRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(EquityHolderRecipient recipient, decimal packageId, decimal userId);
        decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId);
        decimal? GetExercisePackageCodeId(decimal companyId, string value);
        decimal? GetGrantPackageCodeId(decimal companyId, string value);
        IEnumerable<string> GetOtherPackageNames(decimal id, decimal companyId);
        IEnumerable<string> GetPackageNames(decimal companyId);
        (int totalData, List<T> packages) GetPackages<T>(int companyId, int pageSize, int page,
            Expression<Func<DistributionPackageQuery, T>> distSelector,
            Expression<Func<DocumentPackageQuery, T>> exerciseSelector,
            Expression<Func<DocumentPackageQuery, T>> grantSelector,
            Expression<Func<DocumentPackageQuery, T>> securityCertificateSelector,
            Expression<Func<DocumentPackageQuery, T>> seedCapitalSelector,
            Expression<Func<DocumentPackageQuery, T>> signatureSelector,
            List<Expression<Func<T, bool>>> filters,
            Func<IQueryable<T>, IQueryable<T>> sorter) where T : QueryResult;
        T GetPackage<T>(decimal companyId, decimal id,
            Expression<Func<DistributionPackageQuery, T>> distSelector,
            Expression<Func<DocumentPackageQuery, T>> exerciseSelector,
            Expression<Func<DocumentPackageQuery, T>> grantSelector,
            Expression<Func<DocumentPackageQuery, T>> securityCertificateSelector,
            Expression<Func<DocumentPackageQuery, T>> seedCapitalSelector,
            Expression<Func<DocumentPackageQuery, T>> signatureSelector) where T : QueryResult;
        void DeletePackage(decimal id, decimal companyId);
        bool PackageExists(decimal id, decimal companyId);
        ISaveResult SaveTransaction(Func<List<decimal>> work);

        /// <summary>
        /// Dummy method, do not use for real functionality.
        /// </summary>
        /// <param name="packageId"></param>
        /// <param name="completed"></param>
        /// <returns></returns>
        decimal AddNewEnvelope(int packageId, EnvelopeStatus completed);
        bool PackageHasEnvelope(decimal id, decimal companyId);
    }
}
