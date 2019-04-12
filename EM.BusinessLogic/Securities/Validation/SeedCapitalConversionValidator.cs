using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    internal sealed class SeedCapitalConversionValidator : AbstractValidator<SeedCapitalConversion>
    {
        public SeedCapitalConversionValidator()
        {
            // Updating existing conversion records is not allowed
            RuleFor(c => c.Id)
                .Equal(0)
                .WithMessage("The conversion record already exists and can't be updated");

            RuleFor(c => c.AdditionalConversionCost)
                .GreaterThanOrEqualTo(0)
                .WithMessage("{PropertyName} must be greater than or equal to 0");
            RuleFor(c => c.DebtIdNumber)
                .NotEmpty()
                .WithMessage("A valid Debt ID is required");

            // Ensure required foreign keys are set or at least not 0
            RuleFor(c => c.CompanyId)
                .GreaterThan(0)
                .WithMessage("The ID of the associated company is required");
            RuleFor(c => c.ConversionSecurityId)
                .GreaterThan(0)
                .WithMessage("The ID of the associated conversion security is required");
            RuleFor(c => c.EquityHolderId)
                .GreaterThan(0)
                .WithMessage("The ID of the associated equity holder is required");
            RuleFor(c => c.SeedCapitalId)
                .GreaterThan(0)
                .WithMessage("The ID of the associated seed capital is required");
            RuleFor(c => c.SeedCapitalIssuanceId)
                .GreaterThan(0)
                .WithMessage("The ID of the associated seed capital issuance is required");
        }
    }
}