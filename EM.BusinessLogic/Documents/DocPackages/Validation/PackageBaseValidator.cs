using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Documents.Recipients.Validation;
using EM.BusinessLogic.Documents.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageBaseValidator<T> : AbstractValidator<T> where T : PackageBase
    {
        public PackageBaseValidator()
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleForEach(x => x.Documents).SetValidator(new DocumentValidator());
            RuleForEach(x => x.Recipients).SetValidator(new PolymorphicValidator<IRecipient>()
                .Add(new CompanyContactRecipientValidator())
                .Add(new DistributionGroupRecipientValidator())
                .Add(new DynamicRecipientValidator())
                .Add(new EquityHolderRecipientValidator()));
        }
    }
}
