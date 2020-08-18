using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class CertificateRepresentationPackageUpdateValidator : PackageBaseValidator<CertificateRepresentationPackage>, ICertificateRepresentationPackageUpdateValidator
    {
        public CertificateRepresentationPackageUpdateValidator(IDocumentManagementRepository documentManagementRepository)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);
            RuleFor(x => x.Documents).NotEmpty();
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetOtherPackageNames(x.CompanyId, x.Id.Value).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
            RuleFor(x => x)
                .Must(x => ValidateSecurity((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Security Link(s) are attached to another Certificate Representation Package");
            RuleFor(x => x)
               .Must(x => ValidatePackageType((int)x.CompanyId, x.Id, documentManagementRepository))
               .WithMessage("Package type change is not allowed after creation.");
            RuleFor(x => x)
                .Must(x => x.Status == PackageStatus.PendingRelease || ValidateLink((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Link type can't be changes after package has been released.");
        }

        private bool ValidateSecurity(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            List<PackageLinkRecipientQuery<Security>> securities = repo.GetLinkedSecurityDetailsNotInPackageCertificateRepresentation(companyId, packageId);

            foreach (var r in recipentsNew.OfType<DynamicRecipient>())
            {
                if (r.Links != null)
                {
                    foreach (var link in r.Links.OfType<SecurityLink>())
                    {
                        if (securities.Any(x => x.LinkedItemQuery.Id == (int)link.SecurityId))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        private bool ValidatePackageType(int companyId, decimal? packageId, IDocumentManagementRepository repo)
        {
            var currentPackage = repo.GetPackage(companyId, (decimal)packageId, new PackageQueryContainer<PackageTypeQuery>
            {
                DistSelector = d => new PackageTypeQuery { PackageType = PackageType.Distribution },
                ExerciseSelector = d => new PackageTypeQuery { PackageType = PackageType.ExerciseAgreement },
                GrantSelector = d => new PackageTypeQuery { PackageType = PackageType.GrantAcceptance },
                CertificateRepresentationSelector = d => new PackageTypeQuery { PackageType = PackageType.CertificateRepresentation },
                SeedCapitalSelector = d => new PackageTypeQuery { PackageType = PackageType.SeedCapitalAcceptance },
                SignatureSelector = d => new PackageTypeQuery { PackageType = PackageType.Signature }
            });

            return currentPackage.PackageType == PackageType.CertificateRepresentation;
        }

        private bool ValidateLink(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            var hasEquityholderLink = repo.EquityholderLinkExists(companyId, (int)packageId);
            var hasPlanLink = repo.PlanLinksExists(companyId, (int)packageId);
            var hasGrantLink = repo.GrantLinksExists(companyId, (int)packageId);
            var hasSeedCapitalLink = repo.SeedCapitialLinksExists(companyId, (int)packageId);
            var hasGrantPackageCodeLink = repo.GrantPackageCodeLinksExists(companyId, (int)packageId);
            var hasSecuritiesLink = repo.SecurityLinksExists(companyId, (int)packageId);
            var hasSecurityIssuesLink = repo.SecurityIssueLinksExists(companyId, (int)packageId);

            foreach (var r in recipentsNew.OfType<DynamicRecipient>())
            {
                if (r.Links != null)
                {
                    foreach (var link in r.Links)
                    {
                        if (link is EquityHolderLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is PlanLink && (hasEquityholderLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if ((link is StockOptionLink || link is RsAwardLink) && (hasPlanLink || hasEquityholderLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is SeedCapitalIssueLink && (hasPlanLink || hasGrantLink || hasEquityholderLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is GrantPackageCodeLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasEquityholderLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is SecurityLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasEquityholderLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is SecurityIssueLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasEquityholderLink))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }
    }
}
