using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Transactions.Validation
{
    public class RestrictedStockEventValidator : AbstractValidator<RestrictedStockEvent>
    {
        public RestrictedStockEventValidator(ITransactionValidationRepository valRepo)
        {
            RuleFor(x => x.EventShares).GreaterThanOrEqualTo(0);
            RuleFor(x => x.DividendEquivalentShares).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FMVonEventDate).GreaterThanOrEqualTo(0);
            RuleFor(x => x.OrdinaryIncome).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SalePrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.SharesSold).GreaterThanOrEqualTo(0);
            RuleFor(x => x.FeesAndCommissions).GreaterThanOrEqualTo(0);
            RuleFor(x => x.CashDistributed).GreaterThanOrEqualTo(0);
        }
    }
}
