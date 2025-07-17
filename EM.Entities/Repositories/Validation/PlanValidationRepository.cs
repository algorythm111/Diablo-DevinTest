using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.Entities.Functions;
using System.Linq;

namespace EM.Entities.Repositories.Validation
{
    public class PlanValidationRepository : SessionInfoRepository, IPlanValidationRepository
    {
        private readonly IFeatureRepository _featureRepository;
        private decimal? _maxGrantNumber;
        public PlanValidationRepository(IOracleContext dbContext, IFeatureRepository featureRepository) : base(dbContext)
        {
            _featureRepository = featureRepository;
        }

        [Trace]
        public bool ValidatePiuDistributionMethod(StockIncentivePlan plan)
        {
            if (_featureRepository.IsFeatureEnabled(FeatureCode.ProfitInterestUnits, plan.CompanyId).Enabled && plan.EnablePiu)
                return !plan.PiuDistributionMethod.Equals(PiuDistributionMethod.Unspecified);
            return true;
        }

        [Trace]
        public bool ValidateEnablePiuFlag(int planId, bool enablePiu)
        {
            if (!enablePiu)
                return !context.BS__EMS_STOCK_OPTION_PLANS.Join(context.EMS_RS_AWARDS, sop => sop.STOCKOPTIONPLANID, rs => rs.STOCKOPTIONPLANID, (sop, rs) => new { sop, rs }).Any(x => x.sop.STOCKOPTIONPLANID == planId && x.rs.RESTRICTEDSTOCKTYPECODE.Equals("PIU"));
            return true;
        }

        [Trace]
        public bool IsCompanyLevelGrantNumber(int companyId)
        {

            var compGrantFlag = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).FirstOrDefault().COMPLEVELGRANTNUMGENFLAG;
            return compGrantFlag == "Y" ? true : false;
        }

        [Trace]
        public bool IsDuplicateGrantNumber(string grantNumber, int planId)
        {
            if (string.IsNullOrEmpty(grantNumber) || planId == 0)
            {
                return false;
            }
            return context.EMS_RS_AWARDS
                .Where(x => x.STOCKOPTIONPLANID == planId).Select(x => x.AWARDNUMBER)
                                        .Union(context.BS__EMS_OPTION_GRANTS.Where(x => x.STOCKOPTIONPLANID == planId).Select(x => x.GRANTNUMBER))
                                        .Any(x => x == grantNumber);
        }

        [Trace]
        public decimal GetMaxGrantNumberForPlan(int planId)
        {
            if (_maxGrantNumber.HasValue && _maxGrantNumber.Value > 0) return _maxGrantNumber.Value;
            _maxGrantNumber = context.EMS_RS_AWARDS.Where(x => x.STOCKOPTIONPLANID == planId).Select(x => OracleFunctions.F_EMS_TO_NUMBER(x.AWARDNUMBER))
                                        .Union(context.BS__EMS_OPTION_GRANTS.Where(x => x.STOCKOPTIONPLANID == planId).Select(x => OracleFunctions.F_EMS_TO_NUMBER(x.GRANTNUMBER)))
                                        .Max(x => x);
            return _maxGrantNumber ?? 0;
        }

        [Trace]
        ///<inheritdoc cref="IPlanValidationRepository.ValidateMergingAndAcquisation(StockIncentivePlan)"/>
        public bool ValidateMergingAndAcquisation(StockIncentivePlan plan)
        {
            if (plan.Id != 0) return true;
            if (!plan.EnableMergingAndAcquisation) return true;

            var mergingAndAcquisationEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.MergingAndAcquisation, plan.CompanyId).Enabled;

            return mergingAndAcquisationEnabled && plan.EnableMergingAndAcquisation && plan.Id == 0;
        }
    }
}
