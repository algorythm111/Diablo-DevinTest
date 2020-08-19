using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Documents.Recipients.Validation;
using EM.BusinessLogic.Documents.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.ServiceModel.Configuration;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageBaseValidator<T> : AbstractValidator<T> where T : PackageBase
    {
        private PackageDtoQuery _packageDetails;
        private readonly PackageQueryContainer<PackageDtoQuery> _packageQuery;
        public PackageBaseValidator(IDocumentManagementRepository documentManagementRepository)
        {
            _packageQuery = new PackageQueryContainer<PackageDtoQuery>
            {
                DistSelector = GetDistributionQuery(),
                ExerciseSelector = GetDocumentPackagesQuery(PackageType.ExerciseAgreement),
                GrantSelector = GetDocumentPackagesQuery(PackageType.GrantAcceptance),
                CertificateRepresentationSelector = GetCertificateRepresentationQuery(),
                SeedCapitalSelector = GetDocumentPackagesQuery(PackageType.SeedCapitalAcceptance),
                SignatureSelector = GetDocumentPackagesQuery(PackageType.Signature)
            };

            RuleFor(x => x.Name).NotEmpty();
            RuleForEach(x => x.Documents).SetValidator(new DocumentValidator());
            RuleForEach(x => x.Recipients).SetValidator(new PolymorphicValidator<IRecipient>()
                .Add(new CompanyContactRecipientValidator())
                .Add(new DynamicRecipientValidator())
                .Add(new EquityHolderRecipientValidator()));
            RuleFor(x => x)
               .Must(x => ValidatePackageType((int)x.CompanyId, x.Id, typeof(T), documentManagementRepository))
               .WithMessage("Package type change is not allowed after creation.");
            RuleFor(x => x)
                .Must(x => x.Status == PackageStatus.PendingRelease || ValidateLink((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Link type can't be changes after package has been released.");
        }

        private bool ValidatePackageType(int companyId, decimal? packageId, Type packageType, IDocumentManagementRepository repo)
        {
            // Create Validation should be skipped
            if (packageId == null || packageId == 0)
            {
                return true;
            }

            if (_packageDetails == null)
            {
                _packageDetails = repo.GetPackage(companyId, (decimal)packageId, _packageQuery);
            }

            return _packageDetails.PackageType == PackageNameToTypeConvert(packageType.Name);
        }

        private bool ValidateLink(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            // Create Validation should be skipped
            if (packageId == null || packageId == 0)
            {
                return true;
            }

            if (_packageDetails == null)
            {
                _packageDetails = repo.GetPackage(companyId, (decimal)packageId, _packageQuery);
            }

            if (_packageDetails.Status == PackageStatus.PendingRelease)
            {
                return true;
            }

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

        private Expression<Func<DistributionPackageQuery, PackageDtoQuery>> GetDistributionQuery()
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = d.EffectiveDate,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = PackageType.Distribution,
                Status = d.EffectiveDate != null ? (d.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released) : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = d.PublicToParticipantPortal
            };
        }

        private Expression<Func<CertificateRepresentationPackageQuery, PackageDtoQuery>> GetCertificateRepresentationQuery()
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = d.EffectiveDate,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = PackageType.CertificateRepresentation,
                Status = d.TotalReleased > 0 ? PackageStatus.Released : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }

        private Expression<Func<DocumentPackageQuery, PackageDtoQuery>> GetDocumentPackagesQuery(PackageType packageType)
        {
            return d => new PackageDtoQuery()
            {
                CompanyId = (int)d.CompanyId,
                Description = d.Description,
                EffectiveDate = null,
                Id = d.Id,
                LastModDateTime = d.LastModDateTime,
                LastModUserId = d.LastModUserId,
                LinkType = d.LinkedType,
                Name = d.Name,
                PackageType = packageType,
                Status = d.TotalReleased > 0 ? PackageStatus.Released : PackageStatus.PendingRelease,
                TotalCompleted = d.TotalCompleted,
                TotalErrors = d.TotalErrors,
                TotalReleased = d.TotalReleased,
                TotalEnvelopeCount = d.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }

        private PackageType PackageNameToTypeConvert(string packageName)
        {
            switch(packageName)
            {
                case "CertificateRepresentationPackage":
                    return PackageType.CertificateRepresentation;
                case "DistributionPackage":
                    return PackageType.Distribution;
                case "ExerciseAgreementPackage":
                    return PackageType.ExerciseAgreement;
                case "GrantAcceptancePackage":
                    return PackageType.GrantAcceptance;
                case "SeedCapitalAcceptancePackage":
                    return PackageType.SeedCapitalAcceptance;
                case "SignaturePackage":
                    return PackageType.Signature;
                default:
                    throw new NotSupportedException(packageName);
            }
        }
    }
}
