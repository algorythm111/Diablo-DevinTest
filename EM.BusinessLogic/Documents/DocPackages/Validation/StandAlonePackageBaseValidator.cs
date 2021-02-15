using EM.BusinessLogic.Documents.DocPackages.Validation.Interfaces;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Documents.Enums;
using FluentValidation;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class StandAlonePackageBaseValidator : PackageBaseValidator<StandAlonePackage>, IStandAlonePackageBaseValidator
    {
        private static HashSet<RecipientLinkType> _allowedLinkTypes = new HashSet<RecipientLinkType>() {
            RecipientLinkType.EquityHolder,
            RecipientLinkType.RsAward,
            RecipientLinkType.StockOption,
            RecipientLinkType.SeedCapitalIssue,
            RecipientLinkType.SecurityIssue,
            RecipientLinkType.Exercise,
            RecipientLinkType.RsEvent,
            RecipientLinkType.PIURepurchase
        };

        public StandAlonePackageBaseValidator(IDocumentManagementRepository documentManagementRepository) : base(documentManagementRepository)
        {
            RuleFor(p => p.Documents).NotEmpty()
                .WithMessage("At least one document must be attached");

            RuleFor(p => p.Recipients).Must(p => p.Count == 1 &&
                p.OfType<DynamicRecipient>().Count() == 1 &&
                p.OfType<DynamicRecipient>().SelectMany(dr => dr.Links).Count() == 1)
                .When(p => p.Recipients.OfType<DynamicRecipient>().All(x => x.DynamicType != RecipientDynamicType.LinkedNone))
                .WithMessage("Must link to one recipient");
            
            RuleFor(p => p.Recipients).Must(p => p.Count == 1 &&
                p.OfType<DynamicRecipient>().Count() == 1 &&
                p.OfType<DynamicRecipient>().SelectMany(dr => dr.Links).Count() == 0)
                .When(p => p.Recipients.OfType<DynamicRecipient>().Any(x => x.DynamicType == RecipientDynamicType.LinkedNone))
                .WithMessage("Must not link to any recipients");
            
            RuleFor(p => p.Recipients)
                .Must(p => p.OfType<DynamicRecipient>().SelectMany(dr => dr.Links).All(l => _allowedLinkTypes.Contains(l.RecipientLinkType)))
                .WithMessage("Invalid Link Type");
        }
    }
}
