using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    class StockSplitValidator : AbstractValidator<StockSplit>
    {
        public StockSplitValidator()
        {
            RuleFor(x => x.SplitRecordDate).NotEmpty();
            RuleFor(x => x.DeclarationDate).NotEmpty();
            RuleFor(x => x.PayableDate).NotEmpty();
            RuleFor(x => x.ExDate).NotEmpty();
            RuleFor(x => x.FractionalShareRounding).NotNull();
            RuleFor(x => x.StockPriceRounding).NotNull();
            RuleFor(x => x.ConversionFactorPostSplit)
                .GreaterThan(1)
                .When(x => x.ConversionFactorPreSplit == 1m)
                .WithMessage("Conversion factor can't be 1:1.");

        }
    }
}
