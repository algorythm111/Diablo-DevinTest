using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class FairMarketValueDefinitionValidator : AbstractValidator<FairMarketValueDefinition>
    {
        public FairMarketValueDefinitionValidator()
        {
            RuleFor(x => x.Basis).NotNull();
            RuleFor(x => x.ExchangeClosedRule).NotNull();
            RuleFor(x => x.PriceDay).NotNull();
            RuleFor(x => x.FairMarketValueType).NotNull();
        }
    }
}
