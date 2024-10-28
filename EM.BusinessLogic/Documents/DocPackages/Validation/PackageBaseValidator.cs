using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Documents.Recipients.Validation;
using EM.BusinessLogic.Documents.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Documents.Enums;
using FluentValidation;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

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
                SignatureSelector = GetDocumentPackagesQuery(PackageType.Signature),
                StandAloneSelector = GetStandAlonePackageQuery()

            };

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100)
                .WithMessage("Package name can't be more than 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(256);

            RuleFor(x => x.Documents)
                .Must(docs =>
                {
                    var i = docs.Select(d => d.DocumentIndex);
                    return !i.GroupBy(x => x).Any(x => x.Count() > 1);
                })
                .Unless(x => x.Documents == null)
                .WithMessage("DocumentIndex must be unique.");

            RuleFor(x => x.Documents)
                .Must(docs =>
                {
                    var n = docs.Select(d => d.Name);
                    return !n.GroupBy(x => x).Any(g => g.Count() > 1);
                })
                .Unless(x => x.Documents == null)
                .WithMessage("Document Name must be unique within a package.");

            RuleFor(x => x.Documents)
                .Must(docs =>
                {
                    var totalContentLength = docs.Sum(d => d.ContentLength);
                    return totalContentLength <= 20 * 1000 * 1000;
                })
                .Unless(x => x.Documents == null);

            RuleFor(x => x.Documents)
                .Must(documents =>
                {
                    return documents.Count <= 10;
                })
                .Unless(x => x.Documents == null)
                .WithMessage("Cannot attach more than 10 documents.");

            When(x => x.Type == PackageType.ExerciseAgreement || x.Type == PackageType.StandAlone, () =>
                RuleFor(x => x.Documents)
                    .NotEmpty()
                    .WithMessage("At least one document must be attached.")
            ).Otherwise(() =>
                RuleFor(x => x.Documents)
                    .NotEmpty()
                    .WithMessage("No document attached.")
                    .WithSeverity(Severity.Warning)
            );

            RuleFor(x => x.Recipients)
                .Must(docs =>
                {
                    var recipientCount = docs.Count(r => !(r is DynamicRecipient dr && dr.DynamicType == RecipientDynamicType.LinkedNone));
                    return recipientCount <= 10;
                })
                .Unless(x => x.Recipients == null)
                .WithMessage("Cannot add more than 10 recipients.");

            RuleFor(x => x.Recipients)
                .Must(x => x.Any(r => r.Role == RecipientRole.Signer && !(r is DynamicRecipient dr && dr.DynamicType == RecipientDynamicType.LinkedNone)))
                .When(x => x.Recipients.Any(r => r.Authentication != RecipientAuth.Portal))
                .Unless(x => x.Recipients == null)
                .WithMessage("There is no recipient with a signing role added to the package. Add a signer or make sure all recipients are Participant Portal users.");

            RuleFor(x => x.Recipients)
                .Must(r => !r.OfType<CompanyContactRecipient>().GroupBy(x => x.CompanyContactId).Any(x => x.Count() > 1))
                .WithMessage("Company contact recipients may not duplicate.")
                .Must(r => !r.OfType<EquityHolderRecipient>().GroupBy(x => x.EquityHolderId).Any(x => x.Count() > 1))
                .WithMessage("Participant recipients may not duplicate.")
                .Unless(x => x.Recipients == null);

            RuleForEach(x => x.Documents).SetValidator(new DocumentValidator(documentManagementRepository));
            RuleForEach(x => x.Recipients).SetInheritanceValidator(v =>
            {
                v.Add(new CompanyContactRecipientValidator());
                v.Add(new DynamicRecipientValidator());
                v.Add(new EquityHolderRecipientValidator());
            });
            RuleFor(x => x)
               .Must(x => ValidatePackageType((int)x.CompanyId, x.Id, x.Type, documentManagementRepository))
               .WithMessage("Package type change is not allowed after creation.");
            RuleFor(x => x)
                .Must(x => ValidateLink((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Link type can't be changes after package has been released.");
        }

        [Trace]
        private bool ValidatePackageType(int companyId, decimal? packageId, PackageType type, IDocumentManagementRepository repo)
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

            if (_packageDetails == null)
            {
                return false;
            }

            return _packageDetails.PackageType == type;
        }

        [Trace]
        private bool ValidateLink(int companyId, decimal? packageId, IList<IRecipient> recipientsNew, IDocumentManagementRepository repo)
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

            if (_packageDetails == null)
            {
                return false;
            }

            if (_packageDetails.Status == PackageStatus.PendingRelease)
            {
                return true;
            }

            var hasEquityHolderLink = repo.EquityholderLinkExists(companyId, (int)packageId);
            var hasPlanLink = repo.PlanLinksExists(companyId, (int)packageId);
            var hasGrantLink = repo.GrantLinksExists(companyId, (int)packageId);
            var hasSeedCapitalLink = repo.SeedCapitialLinksExists(companyId, (int)packageId);
            var hasGrantPackageCodeLink = repo.GrantPackageCodeLinksExists(companyId, (int)packageId);
            var hasSecuritiesLink = repo.SecurityLinksExists(companyId, (int)packageId);
            var hasSecurityIssuesLink = repo.SecurityIssueLinksExists(companyId, (int)packageId);

            foreach (var r in recipientsNew.OfType<DynamicRecipient>())
            {
                if (r.Links != null)
                {
                    foreach (var link in r.Links)
                    {
                        if (link is EquityHolderLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is PlanLink && (hasEquityHolderLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if ((link is StockOptionLink || link is RsAwardLink) && (hasPlanLink || hasEquityHolderLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is SeedCapitalIssueLink && (hasPlanLink || hasGrantLink || hasEquityHolderLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is GrantPackageCodeLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasEquityHolderLink || hasSecuritiesLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is SecurityLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasEquityHolderLink || hasSecurityIssuesLink))
                        {
                            return false;
                        }
                        else if (link is SecurityIssueLink && (hasPlanLink || hasGrantLink || hasSeedCapitalLink || hasGrantPackageCodeLink || hasSecuritiesLink || hasEquityHolderLink))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        [Trace]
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

        [Trace]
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

        [Trace]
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

        [Trace]
        private Expression<Func<StandAlonePackageQuery, PackageDtoQuery>> GetStandAlonePackageQuery()
        {
            return p => new PackageDtoQuery()
            {
                CompanyId = (int)p.CompanyId,
                Description = p.Description,
                EffectiveDate = p.EffectiveDate,
                Id = p.Id,
                LastModDateTime = p.LastModDateTime,
                LastModUserId = p.LastModUserId,
                LinkType = p.LinkedType,
                Name = p.Name,
                PackageType = PackageType.StandAlone,
                // Status should always be released, but if we let them adjust in the future, want to be prepared
                Status = p.EffectiveDate != null ? (p.EffectiveDate > DateTime.Now ? PackageStatus.PendingRelease : PackageStatus.Released) : PackageStatus.PendingRelease,
                TotalCompleted = p.TotalCompleted,
                TotalErrors = p.TotalErrors,
                TotalReleased = p.TotalReleased,
                TotalEnvelopeCount = p.TotalEnvelopes,
                PublicToParticipantPortal = null
            };
        }
    }
}
