using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    class PeerGroupCalcTickerValidator : AbstractValidator<PeerGroupCalcTicker>
    {
        public PeerGroupCalcTickerValidator()
        {
            RuleFor(x => x.TickerSymbol).NotEmpty();
        }
    }
}
