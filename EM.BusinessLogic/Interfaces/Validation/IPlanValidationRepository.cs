using EM.BusinessLogic.Plans;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IPlanValidationRepository
    {
        bool ValidatePiuDistributionMethod(StockIncentivePlan plan);
        bool ValidateEnablePiuFlag(int planId, bool enablePiu);
    }
}
