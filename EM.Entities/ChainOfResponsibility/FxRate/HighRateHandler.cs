using EM.BusinessLogic.FxRates;
using EM.Entities.ChainOfResponsibility.Interfaces;
using FluentValidation;

namespace EM.Entities.ChainOfResponsibility.FxRate
{
    //public class HighRateHandler : IHandler<FxRateToCreate>
    //{
    //    private IHandler<FxRateToCreate> _successor;

    //    public void Handle(FxRateToCreate fxRate)
    //    {
    //        if (fxRate.HighRate == 0 || fxRate.HighRate < fxRate.LowRate || fxRate.HighRate < fxRate.ClosingRate
    //            || fxRate.HighRate < fxRate.AverageRate || fxRate.HighRate < fxRate.OpeningRate)
    //        {
    //            throw new ValidationException("Invalid high rate.");
    //        }
    //        else if (fxRate.SpecialRate.HasValue && fxRate.HighRate < fxRate.SpecialRate.Value)
    //        {
    //            throw new ValidationException("Invalid high rate.");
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
