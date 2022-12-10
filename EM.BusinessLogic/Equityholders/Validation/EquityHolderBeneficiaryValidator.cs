using EM.DTO.Documents.Enums;
using EM.Utilities;
using FluentValidation;

namespace EM.BusinessLogic.Equityholders.Validation
{
    public class EquityHolderBeneficiaryValidator : AbstractValidator<EquityHolderBeneficiary>
    {
        public EquityHolderBeneficiaryValidator()
        {
            RuleFor(x => x.FirstName).MaximumLength(50);
            RuleFor(x => x.LastName).MaximumLength(50);
            RuleFor(x => x.MiddleInitial).MaximumLength(1);
            RuleFor(x => x.EmailAddress).MaximumLength(120); // DB and RFC: 254, eSign: 120
            RuleFor(x => x.CellPhone).MaximumLength(15);

            RuleFor(x => x.CellPhone)
                .Must(x => new PhoneNumberUtilProxy().IsValidNumber(x))
                .Unless(x => string.IsNullOrEmpty(x.CellPhone))
                .WithMessage("Please provide valid US or international phone number.");

            When(x => x.IsActive || x.CompanyContactId.HasValue, () =>
            {
                RuleFor(x => x.LookupId).NotEmpty();
                RuleFor(x => x.FirstName).NotEmpty();
                RuleFor(x => x.LastName).NotEmpty();

                RuleFor(x => x.EmailAddress)
                    .NotEmpty()
                    .When(x => string.IsNullOrEmpty(x.CellPhone) || x.AuthType == RecipientAuth.EmailTwoFactor);

                RuleFor(x => x.CellPhone)
                    .NotEmpty()
                    .When(x => string.IsNullOrEmpty(x.EmailAddress) || x.AuthType == RecipientAuth.SmsTwoFactor);
            });
        }
    }
}
