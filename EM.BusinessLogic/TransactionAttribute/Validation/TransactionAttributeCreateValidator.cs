using FluentValidation;

namespace EM.BusinessLogic.TransactionAttribute.Validation
{
    public class TransactionAttributeCreateValidator : AbstractValidator<TransactionAttributeToCreate>
    {
        public TransactionAttributeCreateValidator()
        {
            Include(x => new TransactionAttributeValidator());
        }
    }
}
