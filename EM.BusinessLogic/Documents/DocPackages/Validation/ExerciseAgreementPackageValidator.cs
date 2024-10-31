using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Queries;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Plans.Queries;
using EM.DTO.Documents.Enums;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class ExerciseAgreementPackageValidator : AbstractValidator<ExerciseAgreementPackage>
    {
        // The below code moved in here from ExerciseAgreementPackageCreateValidator
        // and ExerciseAgreementPackageUpdateValidator to eliminate code duplication.
        // All credits to original committers...
        public ExerciseAgreementPackageValidator(IDocumentManagementRepository documentManagementRepository)
        {
            RuleFor(x => x.Recipients)
                .NotEmpty()
                .Must(x => x.OfType<DynamicRecipient>()
                            .Count(y => y.DynamicType == RecipientDynamicType.LinkedPlans
                                     || y.DynamicType == RecipientDynamicType.LinkedGrantPackageCodes) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to plan or grant package code")
                .Must(x => !x.OfType<DynamicRecipient>()
                             .Any(r => r.DynamicType == RecipientDynamicType.LinkedBeneficiary))
                .WithMessage("Package of this type cannot have banaficiaries.");

            RuleFor(x => x)
                .Must(x => ValidateGrantPackCodes((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Grant Package Code(s) are attached to another Exercise Agreement Package");

            RuleFor(x => x)
                .Must(x => ValidatePlans((int)x.CompanyId, x.Id, x.Recipients, documentManagementRepository))
                .WithMessage("Plan(s) are attached to another Exercise Agreement Package");
        }

        [Trace]
        private bool ValidateGrantPackCodes(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            List<LookupRecipientLinkQuery> grantPackageCodes = repo.GetLinkedGrantPackageCodeDetailsNotInPackageExerciseAgreement(companyId, packageId);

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

        [Trace]
        private bool ValidatePlans(int companyId, decimal? packageId, IList<IRecipient> recipentsNew, IDocumentManagementRepository repo)
        {
            List<PackageLinkRecipientQuery<PlanQuery>> linkedPlans = repo.GetLinkedPlanDetailsNotInPackageExerciseAgreement(companyId, packageId);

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
