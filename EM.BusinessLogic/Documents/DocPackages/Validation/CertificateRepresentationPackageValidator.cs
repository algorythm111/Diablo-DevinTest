using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities;
using FluentValidation;
using FluentValidation.Internal;
using FluentValidation.Results;
using FluentValidation.Validators;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class CertificateRepresentationPackageValidator : PackageBaseValidator<CertificateRepresentationPackage>
    {
        private readonly IDocumentManagementRepository _documentManagementRepository;

        public CertificateRepresentationPackageValidator(IDocumentManagementRepository documentManagementRepository)
            : base(documentManagementRepository)
        {
            _documentManagementRepository = documentManagementRepository;

            RuleFor(x => x.Documents)
                .NotEmpty()
                .When(x => x.EffectiveDate.HasValue)
                .WithMessage("Certificate Representation Packages may not be activated without at least one document.");

            RuleFor(x => x)
                .Must(x => ValidateSecurity((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Security Link(s) are attached to another Certificate Representation Package");

            RuleFor(x => x)
                .Custom(ValidateSecurityTransactions);
        }

        [Trace]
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

        [Trace]
        private void ValidateSecurityTransactions(CertificateRepresentationPackage package, ValidationContext<CertificateRepresentationPackage> context) 
        {
            var securityIssueIds = package.Recipients
                .OfType<DynamicRecipient>()
                .Where(x => x.Links != null)
                .SelectMany(x => x.Links.OfType<SecurityIssueLink>())
                .Select(x => (int)x.SecurityIssueId)
                .ToList();

            var securityIssues = _documentManagementRepository
                .GetSecurityTransactionAttachedToAnotherCertificateRepresentationPackage(securityIssueIds, package.Id, (int)package.CompanyId);

            string template = "Security Transaction '{CertNum}' is already attached to package '{PackageName}'";
            foreach (var securityIssue in securityIssues)
            {
                var formatter = new MessageFormatter();
                formatter.AppendArgument("CertNum", securityIssue.CertificateNumber);
                formatter.AppendArgument("PackageName", securityIssue.PackageName);
                var message = formatter.BuildMessage(template);
                var failure = new ValidationFailure(nameof(package.Recipients), message, securityIssue);
                context.AddFailure(failure);
            }
        }
    }
}
