using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Extensions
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
