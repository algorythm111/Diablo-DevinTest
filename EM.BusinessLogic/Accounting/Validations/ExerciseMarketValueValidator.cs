using EM.BusinessLogic.Accounting.RechargeDetails;
using FluentValidation;


namespace EM.BusinessLogic.Accounting.Validations
{
    public class ExerciseMarketValueValidator : AbstractValidator<ExerciseMarketValue>
    {
        public ExerciseMarketValueValidator()
        {
            RuleFor(x => x.CountryCode).NotEmpty();
            RuleFor(x => x.EffectiveDate).NotEmpty();
            RuleFor(x => x.MarketValue).NotEmpty();
        }

    }
}
