using EM.BusinessLogic.Awards.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Dividends.Validations
{
    public class DEUValidator : AbstractValidator<DEU>
    {
        public DEUValidator()
        {
            RuleFor(x => x.PaymentMethod).NotNull();
            RuleFor(x => x.Identifier).NotNull();
            RuleFor(x => x.Identifier).Must(x=>x.Length <= 25).WithMessage("Identifier cannot be more than 25 characters.");
            RuleFor(x => x.RecordDate).NotNull();
            RuleFor(x => x.PaymentDate).NotNull();
            RuleFor(x => x.PaymentAmountPerUnit).NotNull();
            RuleFor(x => x.FmvForRecordDate).NotNull().When(x => x.PaymentMethod == DividendEquivalentType.Stock);
        }
    }
}
