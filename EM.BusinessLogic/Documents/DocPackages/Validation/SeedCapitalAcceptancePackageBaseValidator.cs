using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class SeedCapitalAcceptancePackageBaseValidator : PackageBaseValidator<SeedCapitalAcceptancePackage>, ISeedCapitalAcceptancePackageCreateValidator
    {
        public SeedCapitalAcceptancePackageBaseValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
            RuleFor(x => x.Documents).Must(x => x.Any(y => y.UseMergeTags == true))
                .WithMessage("Package must have at least one document that uses merge tags");
            RuleFor(x => x.Recipients).Must(x => x.OfType<DynamicRecipient>().Count(y => y.DynamicType == RecipientDynamicType.LinkedGrantPackageCodes) == 1)
                .WithMessage($"Package must have a dynamic recipient that links to grant package codes.");
         
            RuleFor(x => x.Recipients)
                .Must(x => x.OfType<DynamicRecipient>().SelectMany(r => r.Links).All(l => l.RecipientLinkType == RecipientLinkType.GrantPackageCode))
                .WithMessage("Package must be linked to Grant Package Codes.");
            RuleFor(x => x)
                .Must(x =>
                {
                    var otherPackageGpc = documentManagementRepository.GetLinkedGrantPackageCodeDetailsNotInPackageSeedCapital((int)x.CompanyId, x.Id);
                    var inUseGrantPackageCode = otherPackageGpc.Join(x.Recipients.OfType<DynamicRecipient>().SelectMany(r => r.Links).OfType<GrantPackageCodeLink>(),
                        o => o.Id,
                       l => l.GrantPackageCodeId,
                       (o, l) => new { Other = o, Link = l });

                    return inUseGrantPackageCode.Count() == 0;
                })
                .WithMessage("Package contains grant package codes used in other Seed Capital Packages.");
        }
    }
}
