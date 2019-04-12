using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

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
        }

        public bool IsNameUnique(ITaxValidationRepository repo, string name, int companyId)
        {
            return !repo.IsDuplicateName(name, companyId);
        }
    }
}
