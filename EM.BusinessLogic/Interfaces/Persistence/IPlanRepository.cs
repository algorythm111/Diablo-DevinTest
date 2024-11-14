using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IPlanRepository
    {
        int PlansWithoutFMVRecords(int companyId);
        int PlansWithoutexercisePaymentRounding(int companyId);
        List<StockIncentivePlan> GetPlans(int companyId, bool includeProposed = false);
        StockIncentivePlan GetPlan(int planId, int companyId, bool isProposed = false);
        List<GrantNamingRule> GetPlanOptionGrantNamingRules(int planId, int companyId, bool isProposed = false);
        List<PlanProvision> GetPlanProvisions(int planId, int companyId, bool isProposed = false);
        List<FairMarketValueDefinition> GetFairMarketValueDefinitions(int planId, int companyId);
        List<RoundingRuleDefinition> GetRoundingRuleDefinitions(int companyId, int? planId = null);
        List<TaxPaymentConfiguration> GetPlanTaxPaymentConfigurations(int planId, int companyId, bool isProposed = false);
        List<DividendEquivalentConfiguration> GetPlanDividendEquivalentConfigurations(int planId, int companyId);
        List<AwardTerminationConfiguration> GetPlanTerminationConfigurations(int planId, int companyId, bool isProposed = false);
        List<ExercisePaymentShareElectionConfiguration> GetPlanExercisePaymentShareElectionConfigurations(int planId, int companyId, bool isProposed = false);
        List<ReserveSharesParameter> GetPlanReserveShareParameters(int planId, int companyId, bool isProposed = false);
        List<ReserveShares> GetPlanReserveShares(int planId, int companyId, bool isProposed = false);
        ISavePlanResult UpdatePlan(StockIncentivePlan plan, int companyId, int userId);
        ISavePlanResult UpdatePlanRights(StockIncentivePlan plan, int companyId, int userId);
        ISavePlanResult CreatePlan(StockIncentivePlan plan, int companyId, int userId);
        ISaveResult DeletePlan(int planId, int companyId, int userId, bool isProposed = false);
        List<string> GetPlanNames(int companyId);
        List<string> GetExercisePackages(int companyId);
        int GetFactoredShares(DateTime grantDate, int planId, decimal sharesGranted, AwardType optionType);
        ISaveResult ConvertProposed(StockIncentivePlan planWithRoundingRules, int companyId, int userId);
        string GetPlanSecurityCurrency(int planId, int companyId);
        bool DoNotDrawSharesFromReservePoolEnabled(int companyId, int planId, bool isProposed);
    }
}
