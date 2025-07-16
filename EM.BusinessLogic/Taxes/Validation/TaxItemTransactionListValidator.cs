using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Translators;
using FluentValidation;

namespace EM.BusinessLogic.Taxes.Validation
{
    public class TaxItemTransactionListValidator : AbstractValidator<List<TaxItemTransaction>>
    {
        public TaxItemTransactionListValidator(ITransactionEnumTranslator transactionEnumTranslator)
        {
            RuleForEach(x => x).SetValidator(new TaxItemTransactionValidator(transactionEnumTranslator));
        }
    }
}
