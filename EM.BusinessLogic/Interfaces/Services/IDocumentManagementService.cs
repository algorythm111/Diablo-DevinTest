using EM.BusinessLogic.Documents;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Envelopes;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Documents;
using System.Collections.Generic;
using System.Web;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IDocumentManagementService
    {
        decimal AddNewLink(Documents.Links.EquityHolder link, decimal recipientId, decimal userId);
        decimal AddNewLink(Exercise link, decimal recipientId, decimal userId);
        decimal AddNewLink(Plan link, decimal recipientId, decimal userId);
        decimal AddNewLink(RsAward link, decimal recipientId, decimal userId);
        PackageDTO CreateDto(SeedCapitalAcceptance seedCapitalAcceptance);
        PackageDTO CreateDto(GrantAcceptance grantAcceptance);
        PackageDTO CreateDto(ExerciseAcceptance exerciseAcceptance);
        PackageDTO CreateDto(Signature signature);
        PackageDTO CreateDto(Distribution distribution);
        decimal AddNewLink(Security link, decimal recipientId, decimal userId);
        decimal AddNewLink(SecurityIssue link, decimal recipientId, decimal userId);
        decimal AddNewLink(SeedCapitalIssue link, decimal recipientId, decimal userId);
        decimal AddNewLink(StockOption link, decimal recipientId, decimal userId);
        decimal AddNewRecipient(CompanyContact recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(DistributionGroup recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(Dynamic recipient, decimal packageId, decimal userId);
        decimal AddNewRecipient(Documents.Recipients.EquityHolder recipient, decimal packageId, decimal userId);
        void AttachPackageFiles(IList<Document> documents, HttpFileCollection files);
        ISaveResult CreatePackage(Distribution package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(ExerciseAcceptance package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(GrantAcceptance package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(SeedCapitalAcceptance package, decimal userId, decimal companyId);
        ISaveResult CreatePackage(Signature package, decimal userId, decimal companyId);
        ISaveResult DeletePackage(decimal id, decimal companyId);
        (List<PackageDTO> pageData, int filterCount) GetPackages(int companyID, int pageSize, int page, Dictionary<string, List<string>> filter, SortDTO sortDto);
        ISaveResult UpdatePackage(Distribution package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(ExerciseAcceptance package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(GrantAcceptance package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(SeedCapitalAcceptance package, decimal userId, decimal companyId);
        ISaveResult UpdatePackage(Signature package, decimal userId, decimal companyId);
    }
}
