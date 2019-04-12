using EM.BusinessLogic.Accounting.RechargeDetails;
using FluentValidation;


namespace EM.BusinessLogic.Accounting.Validations
{
    public class LegalEntityValidator : AbstractValidator<LegalEntity>
    {
        public LegalEntityValidator()
        {
            RuleFor(x => x.LookupId).NotEmpty();
        }

    }
}
