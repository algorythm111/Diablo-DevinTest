using EM.BusinessLogic.Plans;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IPlanValidationRepository
    {
        bool ValidatePiuDistributionMethod(StockIncentivePlan plan);
        bool ValidateEnablePiuFlag(int planId, bool enablePiu);
        bool IsDuplicateGrantNumber(string grantNumber, int planId);
        bool IsCompanyLevelGrantNumber(int companyId);
        decimal GetMaxGrantNumberForPlan(int planId);
        /// <summary>
        /// Validate merging and acquisition rules for a stock incentive plan.
        /// </summary>
        /// <param name="plan"></param>
        /// <returns>True when feature-flag is enable for create plan feature</returns>
        bool ValidateMergingAndAcquisation(StockIncentivePlan plan);
    }
}
