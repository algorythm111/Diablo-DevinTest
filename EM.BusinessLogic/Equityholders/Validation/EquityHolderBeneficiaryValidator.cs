using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderBeneficiaryValidator : AbstractValidator<EquityHolderBeneficiary>
    {
        public EquityHolderBeneficiaryValidator()
        {
            When(x => x.IsActive, () =>
            {
                RuleFor(x => x.LookupId).NotEmpty();
                RuleFor(x => x.FirstName).NotEmpty();
                RuleFor(x => x.LastName).NotEmpty();
                RuleFor(x => x.EmailAddress).NotEmpty().When(x => string.IsNullOrEmpty(x.CellPhone));
                RuleFor(x => x.CellPhone).NotEmpty().When(x => string.IsNullOrEmpty(x.EmailAddress));
            });

            RuleFor(x => x.CellPhone)
                .Must(x => new PhoneNumberUtilProxy().IsValidNumber(x))
                .Unless(x => string.IsNullOrEmpty(x.CellPhone))
                .WithMessage("Please provide valid US or international phone number.");
        }
    }
}
