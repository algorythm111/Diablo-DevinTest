using EM.BusinessLogic.Interfaces.Persistence;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class SecurityTransferValidator : AbstractValidator<SecurityTransfer>
    {
        public SecurityTransferValidator(ITransactionRepository repo)
        {
            RuleFor(x => x.OriginalSecurityTransactionId).NotNull();
            RuleFor(x => x.SharesTransferred).NotEmpty();
            RuleFor(x => x.SharesTransferred).GreaterThan(0);
            RuleFor(x => x.TransferDate).NotEmpty();
            RuleFor(x => x.TargetEquityholderId).NotEmpty();
        }
    }
}
