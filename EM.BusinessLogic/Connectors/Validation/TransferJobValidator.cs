using FluentValidation;

namespace EM.BusinessLogic.Connectors.Validation
{
    public class TransferJobValidator : AbstractValidator<TransferJob>
    {
        public TransferJobValidator()
        {
            RuleFor(x => x.Retries).GreaterThanOrEqualTo(0);
        }
    }
}
