using EM.BusinessLogic.Common.Validation;
using EM.BusinessLogic.Documents.Recipients;
using EM.BusinessLogic.Documents.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Documents.DocPackages.Validation
{
    public class PackageBaseValidator<T> : AbstractValidator<T> where T : PackageBase
    {
        public PackageBaseValidator()
        {
            RuleFor(x => x.Id.Value).GreaterThan(0).When(x => x.Id.HasValue);
            RuleFor(x => x.Name).NotEmpty();
            RuleForEach(x => x.Documents).SetValidator(new DocumentValidator());
            RuleForEach(x => x.Recipients).SetValidator(new PolymorphicValidator<IRecipient>()
                .Add(new Recipients.Validation.CompanyContactValidator())
                .Add(new Recipients.Validation.DistributionGroupValidator())
                .Add(new Recipients.Validation.DynamicValidator())
                .Add(new Recipients.Validation.EquityHolderValidator()));
        }
    }
}
