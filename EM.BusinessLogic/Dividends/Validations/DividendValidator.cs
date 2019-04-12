using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Dividends.Validations
{
    public class DividendValidator : AbstractValidator<Dividend>
    {
        public DividendValidator()
        {
            RuleFor(x => x.Identifier).NotEmpty();
            RuleFor(x => x.Identifier).Must(x=>x.Length <= 25).WithMessage("Identifier cannot be more than 25 characters.");
            RuleFor(x => x.RecordDate).NotNull();
            RuleFor(x => x.PaymentDate).NotNull();
            RuleFor(x => x.AppliesTo).NotNull();
            RuleFor(x => x.PaymentMethod).NotNull();
            RuleFor(x => x.CalculationMethod).NotNull();
            RuleFor(x => x.SecurityId).NotNull().When(x => x.AppliesTo == DividendAppliesTo.Security);
            RuleFor(x => x.StockOptionPlanId).NotNull().When(x => x.AppliesTo == DividendAppliesTo.Grant);
            RuleFor(x => x.RestrictedStockTypeCode).NotNull().When(x => x.AppliesTo == DividendAppliesTo.Grant);
            RuleFor(x => x.DividendRoundingRule).NotNull().When(x => x.PaymentMethod == DividendEquivalentType.Stock);
            RuleFor(x => x.TaxableCompFMV).NotNull().When(x => x.PaymentMethod == DividendEquivalentType.Stock);
        }
    }
}
