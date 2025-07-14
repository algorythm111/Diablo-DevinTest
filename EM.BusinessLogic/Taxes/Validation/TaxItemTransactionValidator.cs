using EM.BusinessLogic.Interfaces.Translators;
using FluentValidation;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxItemTransactionValidator : AbstractValidator<TaxItemTransaction>
    {
        public TaxItemTransactionValidator(ITransactionEnumTranslator transactionEnumTranslator)
        {
            RuleFor(x => x.TransactionTypeCode)
                .NotEmpty()
                .Must(code => IsValidTransactionType(code, transactionEnumTranslator))
                .WithMessage("Invalid transaction type code.");

            RuleFor(x => x.TaxItems).NotNull();

            RuleForEach(x => x.TaxItems).Must(item => item.Id > 0).When(x => x.TaxItems != null);
        }

        private bool IsValidTransactionType(string code, ITransactionEnumTranslator transactionEnumTranslator)
        {
            try
            {
                transactionEnumTranslator.TranslateTransactionType(code, true);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
