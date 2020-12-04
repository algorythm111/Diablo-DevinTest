using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class GrantAcceptancePackageUpdateValidator : PackageBaseValidator<GrantAcceptancePackage>, IGrantAcceptancePackageUpdateValidator
    {
        public GrantAcceptancePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);
            RuleFor(x => x.Documents).NotEmpty().Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).NotEmpty().Must(x => x.OfType<DynamicRecipient>().Count(y => y.DynamicType == RecipientDynamicType.LinkedGrantPackageCodes) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to grant acceptance code");
            RuleFor(x => x).Must(x => documentManagementRepository.PackageExists(x.Id.Value, x.CompanyId)).When(x => x.Id.HasValue);
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetOtherPackageNames(x.CompanyId, x.Id.Value).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
            RuleFor(x => x)
                .Must(x => ValidateGrantPackCodes((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Grant Package Code(s) are attached to another Grant Acceptance Package");
        }

        [Trace]
        private bool ValidateGrantPackCodes(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            List<LookupRecipientLinkQuery> grantPackageCodes = repo.GetLinkedGrantPackageCodeDetailsNotInPackageGrantAcceptance(companyId, packageId);

            foreach (var r in recipentsNew.OfType<DynamicRecipient>())
            {
                if (r.Links != null)
                {
                    foreach (var link in r.Links.OfType<GrantPackageCodeLink>())
                    {
                        if (grantPackageCodes.Any(x => x.Id == (int)link.GrantPackageCodeId))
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
