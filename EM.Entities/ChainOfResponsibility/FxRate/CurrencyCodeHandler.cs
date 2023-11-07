using EM.BusinessLogic.FxRates;
using EM.Entities.ChainOfResponsibility.Interfaces;
using FluentValidation;
using System;

namespace EM.Entities.ChainOfResponsibility.FxRate
{
    public class CurrencyCodeHandler : IHandler<FxRateCreateRequest>
    {
        private IHandler<FxRateCreateRequest> _successor;

        public void Handle(FxRateCreateRequest fxRate)
        {
            if (fxRate.FromCurrency.Equals(fxRate.ToCurrency, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException("From currency and To currency can not be same.");
            }

            // go to the next handler
            _successor?.Handle(fxRate);
        }

        public IHandler<FxRateCreateRequest> SetSuccessor(IHandler<FxRateCreateRequest> successor)
        {
            _successor = successor;
            return successor;
        }
    }
}
