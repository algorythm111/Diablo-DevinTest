using EM.BusinessLogic.FxRates;
using EM.Entities.ChainOfResponsibility.Interfaces;
using FluentValidation;

namespace EM.Entities.ChainOfResponsibility.FxRate
{
    public class LowRateHandler : IHandler<FxRateCreateRequest>
    {
        private IHandler<FxRateCreateRequest> _successor;

        public void Handle(FxRateCreateRequest fxRate)
        {
            if (fxRate.LowRate == 0 || fxRate.LowRate > fxRate.HighRate || fxRate.LowRate > fxRate.ClosingRate
                || fxRate.LowRate > fxRate.AverageRate || fxRate.LowRate > fxRate.OpeningRate)
            {
                throw new ValidationException("Invalid low rate.");
            }
            else if (fxRate.SpecialRate.HasValue && fxRate.HighRate < fxRate.SpecialRate.Value)
            {
                throw new ValidationException("Invalid low rate.");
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
