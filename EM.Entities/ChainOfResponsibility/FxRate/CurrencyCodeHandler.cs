using EM.BusinessLogic.FxRates;
using EM.Entities.ChainOfResponsibility.Interfaces;
using FluentValidation;
using System;

namespace EM.Entities.ChainOfResponsibility.FxRate
{
    //public class CurrencyCodeHandler : IHandler<FxRateToCreate>
    //{
    //    private IHandler<FxRateToCreate> _successor;

    //    public void Handle(FxRateToCreate fxRate)
    //    {
    //        if (fxRate.FromCurrency.Equals(fxRate.ToCurrency, StringComparison.OrdinalIgnoreCase))
    //        {
    //            throw new ValidationException("From currency and To currency can not be same.");
    //        }

    //        // go to the next handler
    //        _successor?.Handle(fxRate);
    //    }

    //    public IHandler<FxRateToCreate> SetSuccessor(IHandler<FxRateToCreate> successor)
    //    {
    //        _successor = successor;
    //        return successor;
    //    }
    //}
}
