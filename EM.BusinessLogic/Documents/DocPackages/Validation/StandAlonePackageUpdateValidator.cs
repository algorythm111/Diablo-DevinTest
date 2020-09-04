using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class StandAlonePackageUpdateValidator : PackageBaseValidator<StandAlonePackage>, IStandAlonePackageUpdateValidator
    {
        // TODO: Consolidate this with CreateValidator
        private static HashSet<RecipientLinkType> _allowedLinkTypes = new HashSet<RecipientLinkType>() {
            RecipientLinkType.EquityHolder,
            RecipientLinkType.RsAward,
            RecipientLinkType.StockOption,
            RecipientLinkType.SeedCapitalIssue,
            RecipientLinkType.SecurityIssue,
            RecipientLinkType.Exercise
        };

        public StandAlonePackageUpdateValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
            RuleFor(p => p.Documents).NotEmpty()
                .WithMessage("At least one document must be attached");
            RuleFor(p => p.Recipients)
                .Must(r => r.Count == 1)
                .WithMessage("Must link to one recipient");
            RuleForEach(p => p.Recipients)
                .Must(r => r is DynamicRecipient)
                .WithMessage("Must link to one recipient");
            RuleFor(p => p.Recipients.OfType<DynamicRecipient>().SelectMany(r => r.Links))
                .Must(l => l.Count() == 1)
                .WithMessage("Must link to one recipient");
            RuleFor(l => l.Recipients.OfType<DynamicRecipient>().SelectMany(r => r.Links))
                .Must(links => links.All(l => _allowedLinkTypes.Contains(l.RecipientLinkType)))
                .WithMessage("Invalid Link Type");
        }
    }
}
