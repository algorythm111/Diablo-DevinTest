using EM.BusinessLogic.FxRates;
using EM.Entities.ChainOfResponsibility.Interfaces;
using FluentValidation;

namespace EM.Entities.ChainOfResponsibility.FxRate
{
    public class HighRateHandler : IHandler<FxRateCreateRequest>
    {
        private IHandler<FxRateCreateRequest> _successor;

        public void Handle(FxRateCreateRequest fxRate)
        {
            if (fxRate.HighRate == 0 || fxRate.HighRate < fxRate.LowRate || fxRate.HighRate < fxRate.ClosingRate
                || fxRate.HighRate < fxRate.AverageRate || fxRate.HighRate < fxRate.OpeningRate)
            {
                throw new ValidationException("Invalid high rate.");
            }
            else if (fxRate.SpecialRate.HasValue && fxRate.HighRate < fxRate.SpecialRate.Value)
            {
                throw new ValidationException("Invalid high rate.");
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
