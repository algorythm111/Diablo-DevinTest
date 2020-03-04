using System.Collections.Generic;
using EM.BusinessLogic.Plans;

namespace EM.BusinessLogic.Awards.Overrides
{
    public class PlanProvisionOverride
    {       
        public bool AllowEarlyExercise { get; set; }
        public bool RequireExerciseApproval { get; set; }
        public bool AccelerateVesting { get; set; }
        public bool ParticipateInEarnings { get; set; }
        public int AccelerateCalendarYears { get; set; }
        public List<TerminationConfiguration> TerminationOverrides { get; set; }

        public PlanProvisionOverride()
        {
            TerminationOverrides = new List<TerminationConfiguration>();
        }
    }
}
