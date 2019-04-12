using EM.BusinessLogic.Accounting.RechargeDetails;
using FluentValidation;


namespace EM.BusinessLogic.Accounting.Validations
{
    public class CountryRuleValidator : AbstractValidator<CountryRule>
    {
        public CountryRuleValidator()
        {
            RuleFor(x => x.CountryCode).NotEmpty();
            RuleFor(x => x.RuleId).NotEmpty();
            RuleFor(x => x.Basis).NotEmpty();
        }

    }
}
