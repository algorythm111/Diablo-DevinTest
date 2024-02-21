using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Companies;
using EM.Entities.Results;
using LinqKit;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class CompanyPlanRuleRepository : SessionInfoRepository, ICompanyPlanRuleRepository
    {
        private const string RuleNotFound = "Could not find the rule to delete.";
        private const string RuleAssociatedWithPlan = "RE rule is linked to {0} plan.";

        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<CompanyPlanRuleRepository>();
        public CompanyPlanRuleRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        public List<CompanyRule> GetRules(int companyID)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        ///  Delete Company level plan's rule.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [Transaction]
        public async Task<ISaveResult> DeleteCompanyLevelPlanRuleAsync(int companyId, Guid ruleId)
        {
            var result = new SaveResult();
            try
            {
                var rule = await GetCompanyLevelPlanRuleAsync(companyId, ruleId);
                if (rule == default)
                {
                    result.Errors.Add(RuleNotFound);
                    return result;
                }
                if (rule.BS__EMS_Plan_Company_Rules?.Any() ?? false)
                {
                    var associatedPlan = string.Join(",", rule.BS__EMS_Plan_Company_Rules.Select(s => s.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME));
                    result.Errors.Add(string.Format(RuleAssociatedWithPlan, associatedPlan));
                    return result;
                }
                rule.ISDELETED = "Y";
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "There was an error deleting company level plan's rule with id {ruleIds}", string.Join(",", ruleId));
                result.Errors.Add("There was an error while deleting company level plan's rule(s).");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Get the company level plan's rule(s).
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="ruleId"></param>
        /// <returns></returns>
        [Trace]
        private async Task<BS__EMS_Company_Rule> GetCompanyLevelPlanRuleAsync(int companyId, Guid ruleId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_Company_Rule>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.RULEUID == ruleId);
            predicate = predicate.And(x => x.ISDELETED == "N");
            var rule = await context.BS__EMS_Company_Rule.AsExpandable().AsNoTracking().Where(predicate).FirstOrDefaultAsync();
            return rule;
        }

    }
}
