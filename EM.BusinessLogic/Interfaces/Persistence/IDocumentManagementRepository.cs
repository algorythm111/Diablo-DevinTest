using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IDocumentManagementRepository
    {
        decimal AddNewLink(Documents.Links.EquityHolder link, decimal recipientId, decimal userId);
        decimal AddNewLink(Exercise link, decimal recipientId, decimal userId);
        decimal AddNewLink(Plan link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsAward link, decimal recipientId, decimal userId);
        decimal AddNewLink(Security link, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityIssue link, decimal recipientId, decimal userId);
        decimal AddNewLink(SeedCapitalIssue link, decimal recipientId, decimal userId);
        decimal AddNewLink(StockOption link, decimal recipientId, decimal userId);
        decimal AddNewPackage(Distribution package, decimal userId);
        decimal AddNewPackage(ExerciseAcceptance package, decimal? exercisePackageCodeId, decimal userId);
        decimal AddNewPackage(GrantAcceptance package, decimal? grantPackageCodeId, decimal userId);
        decimal AddNewPackage(SeedCapitalAcceptance package, decimal userId);
        decimal AddNewPackage(Signature package, decimal userId);
        decimal AddNewRecipient(CompanyContact recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DistributionGroup recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(Dynamic recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(Documents.Recipients.EquityHolder recipient, decimal packageId, decimal userId);
        decimal AddNewDocument(Document document, decimal companyId, decimal packageId, decimal userId);

        decimal? GetExercisePackageCodeId(decimal companyId, string value);
        decimal? GetGrantPackageCodeId(decimal companyId, string value);
        IEnumerable<string> GetOtherPackageNames(decimal id, decimal companyId);
        IEnumerable<string> GetPackageNames(decimal companyId);
        (int totalData, List<IPackage> packages) GetPackages(int companyId, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto);

        bool PackageExists(decimal id, decimal companyId);
        ISaveResult SaveTransaction(Func<List<decimal>> work);
    }
}
