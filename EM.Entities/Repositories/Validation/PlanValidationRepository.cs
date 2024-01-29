using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans;
using NewRelic.Api.Agent;
using System.Linq;

namespace EM.Entities.Repositories.Validation
{
    public class PlanValidationRepository : SessionInfoRepository, IPlanValidationRepository
    {
        private readonly IFeatureRepository _featureRepository;
        private decimal _maxGrantNumber;
        public PlanValidationRepository(IOracleContext dbContext, IFeatureRepository featureRepository) : base(dbContext)
        {
            _featureRepository = featureRepository;
        }

        [Transaction]
        public bool ValidatePiuDistributionMethod(StockIncentivePlan plan)
        {
            if (_featureRepository.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, plan.CompanyId).Enabled && plan.EnablePiu)
                return !plan.PiuDistributionMethod.Equals(PiuDistributionMethod.Unspecified);
            return true;
        }

        [Transaction]
        public bool ValidateEnablePiuFlag(int planId, bool enablePiu)
        {
            if (!enablePiu)
                return !context.BS__EMS_STOCK_OPTION_PLANS.Join(context.EMS_RS_AWARDS, sop=>sop.STOCKOPTIONPLANID, rs=>rs.STOCKOPTIONPLANID, (sop, rs) => new { sop, rs }).Any(x => x.sop.STOCKOPTIONPLANID == planId && x.rs.RESTRICTEDSTOCKTYPECODE.Equals("PIU"));
            return true;
        }

        [Transaction]
        public bool IsDuplicateGrantNumber(string grantNumber, int planId)
        {
            if (string.IsNullOrEmpty(grantNumber) || planId == 0)
            {
                return false;
            }
            return context.EMS_RS_AWARDS.Where(x => x.STOCKOPTIONPLANID == planId).Select(x => x.AWARDNUMBER)
                                        .Union(context.BS__EMS_OPTION_GRANTS.Where(x => x.STOCKOPTIONPLANID == planId).Select(x => x.GRANTNUMBER))
                                        .Any(x => x == grantNumber);
        }

        [Transaction]
        public decimal GetMaxGrantNumberForPlan(int planId)
        {
            if(_maxGrantNumber> 0) return _maxGrantNumber;
            _maxGrantNumber = context.Database.SqlQuery<decimal>("select max(grantnumber) from ("+
                                                                    "select nvl(max(F_EMS_TO_NUMBER(awardnumber)), 0) " +
                                                                    "as grantnumber " +
                                                                    "from EMS_RS_AWARD where STOCKOPTIONPLANID = :planId " +
                                                                    "union " +
                                                                    "select nvl(max(F_EMS_TO_NUMBER(GRANTNUMBER)), 0) as grantnumber " +
                                                                    "from BS__EMS_OPTION_GRANT where STOCKOPTIONPLANID =  :planId)", planId).FirstOrDefault();

            return _maxGrantNumber;
        }

    }
}
