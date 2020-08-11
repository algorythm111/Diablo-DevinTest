using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.DocPackages;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Factories.Interfaces;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Links.Validation;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Documents.Recipients.Validation
{
    public class DynamicRecipientValidator : RecipientBaseValidator<DynamicRecipient>
    {
        public DynamicRecipientValidator(PackageBase parentPackage, IDocumentManagementRepository documentManagementRepository, IDocumentManagementQueryFactory documentManagementQueryFactory)
        {
            RuleFor(x => x.DynamicType)
                .Must((d, t) => documentManagementRepository.GetPackageRecipient(parentPackage.CompanyId, d.Id.Value, r => new { r.LinkedType },
                    r => new { LinkedType = (RecipientDynamicType?)null },
                    r => new { LinkedType = (RecipientDynamicType?)null },
                    r => new { LinkedType = (RecipientDynamicType?)null }).LinkedType == t)
                .When(x => x.Id.HasValue &&
                    documentManagementRepository.GetPackage(parentPackage.CompanyId, parentPackage.Id.Value, documentManagementQueryFactory.GetPackageSummaryQueries()).Status == PackageStatus.Released)
                .WithMessage("Cannot change link type after package has been released.");

            RuleForEach(x => x.Links).SetValidator(new PolymorphicValidator<ILink>()
                .Add(new EquityHolderLinkValidator())
                .Add(new ExerciseLinkValidator())
                .Add(new GrantPackageCodeLinkValidator())
                .Add(new PlanLinkValidator())
                .Add(new RsAwardLinkValidator())
                .Add(new SecurityIssueLinkValidator())
                .Add(new SecurityLinkValidator())
                .Add(new SeedCapitalIssueLinkValidator())
                .Add(new StockOptionLinkValidator()));
        }
    }
}
