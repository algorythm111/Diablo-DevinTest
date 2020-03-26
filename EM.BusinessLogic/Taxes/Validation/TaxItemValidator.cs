using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Taxes.Enums;
using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxItemValidator : AbstractValidator<TaxItem>
    {
        public TaxItemValidator(ITaxValidationRepository repo)
        {
            RuleFor(x => x.Name).NotEmpty();
            RuleFor(x => x.Code).NotEmpty();
            RuleFor(x => x.Country).NotEmpty();
            RuleFor(x => x).Must(x => IsNameUnique(repo, x.Name, x.companyId)).When(x => x.Id == 0);
            RuleFor(x => x.IsFICAMedicare).Equal(false).When(x => x.TaxItemRates.Any(r => r.RateOrAmountCode == TaxItemType.Amount));
        }

        public bool IsNameUnique(ITaxValidationRepository repo, string name, int companyId)
        {
            return !repo.IsDuplicateName(name, companyId);
        }
    }
}
