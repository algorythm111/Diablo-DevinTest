using EM.BusinessLogic.Plans;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IPlanValidationRepository
    {
        bool ValidatePiuDistributionMethod(StockIncentivePlan plan);
        bool ValidateEnablePiuFlag(int planId, bool enablePiu);
        bool IsDuplicateGrantNumber(string grantNumber, int planId);
        decimal GetMaxGrantNumberForPlan(int planId);
        bool ValidateTermTypeIds(int companyId, params int[] terminationTypeIds);
    }
}
