using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Securities;
using FluentValidation;
using NewRelic.Api.Agent;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class CertificateRepresentationPackageUpdateValidator
        : PackageBaseValidator<CertificateRepresentationPackage>, ICertificateRepresentationPackageUpdateValidator
    {
        public CertificateRepresentationPackageUpdateValidator(IDocumentManagementRepository documentManagementRepository)
            : base(documentManagementRepository)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);

            RuleFor(x => x.Documents)
                .NotEmpty()
                .When(x => x.EffectiveDate.HasValue)
                .WithMessage("Certificate Representation Packages may not be activated without at least one document");

            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetOtherPackageNames(x.CompanyId, x.Id.Value).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");

            RuleFor(x => x)
                .Must(x => ValidateSecurity((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Security Link(s) are attached to another Certificate Representation Package");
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
    }
}
