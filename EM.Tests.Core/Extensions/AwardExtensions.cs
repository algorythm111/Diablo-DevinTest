using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;

namespace EM.Tests.Core.Extensions
{
    public static class AwardExtensions
    {
        public static void SetTerminationOverride(this IAward award, TerminationType terminationType, TerminationAction terminationAction, TerminationExercisePeriod terminationExercisePeriod, int units)
        {
            var terminationOverride = award.PlanProvisionOverride.TerminationOverrides.SingleOrDefault(t => t.TerminationType == terminationType);
            if (terminationOverride == null)
            {
                terminationOverride = new TerminationConfiguration { TerminationType = terminationType };
                award.PlanProvisionOverride.TerminationOverrides.Add(terminationOverride);
            }
            terminationOverride.TerminationAction = terminationAction;
            terminationOverride.TerminationExercisePeriod = terminationExercisePeriod;
            terminationOverride.TerminationExercisePeriodUnits = units;
        }
    }
}
