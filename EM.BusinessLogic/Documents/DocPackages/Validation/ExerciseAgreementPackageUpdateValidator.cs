using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans.Queries;
using EM.Utilities.Extensions;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Documents.Factories.Interfaces;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class ExerciseAgreementPackageUpdateValidator : PackageBaseValidator<ExerciseAgreementPackage>, IExerciseAgreementPackageUpdateValidator
    {
        public ExerciseAgreementPackageUpdateValidator(IDocumentManagementRepository documentManagementRepository, IDocumentManagementQueryFactory documentManagementQueryFactory)
            : base(documentManagementRepository, documentManagementQueryFactory)
        {
            RuleFor(x => x.Id).Must(x => x.HasValue && x.Value > 0);
            RuleFor(x => x.Documents).NotEmpty().Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).NotEmpty().Must(x => x.OfType<DynamicRecipient>().Count(y => y.DynamicType == RecipientDynamicType.LinkedPlans || y.DynamicType == RecipientDynamicType.LinkedGrantPackageCodes) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to plan or grant package code");
            RuleFor(x => x.Name)
                .Must((x, name) => !documentManagementRepository.GetPackageNames(x.CompanyId, x.Id.Value).Any(y => y.Equals(name, System.StringComparison.OrdinalIgnoreCase)))
                .WithMessage("Package name must be unique.");
            RuleFor(x => x)
               .Must(x => ValidateGrantPackCodes((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
               .WithMessage("Grant Package Code(s) are attached to another Exercise Agreement Package");
            RuleFor(x => x)
               .Must(x => ValidatePlans((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
               .WithMessage("Plan(s) are attached to another Exercise Agreement Package");
        }

        private bool ValidateGrantPackCodes(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            List<LookupRecipientLinkQuery> grantPackageCodes = repo.GetLinkedGrantPackageCodeDetailsForExerciseAgreementPkg(companyId, packageId);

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

        private bool ValidatePlans(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            List<PackageLinkRecipientQuery<PlanQuery>> linkedPlans = repo.GetLinkedPlanDetailsForExerciseAgreementPkg(companyId, packageId);

            foreach (var r in recipentsNew.OfType<DynamicRecipient>())
            {
                if (r.Links != null)
                {
                    foreach (var link in r.Links.OfType<PlanLink>())
                    {
                        if (linkedPlans.Any(x => x.LinkedItemQuery.Id == (int)link.StockOptionPlanId))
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
