using System.Collections.Generic;
using EM.DTO.Plans;

namespace EM.DTO.Awards
{
    public class PlanProvisionOverrideDTO
    {
        public List<TerminationConfigurationDTO> TerminationOverrides { get; set; }
        public bool AllowEarlyExercise { get; set; }
        public bool RequireExerciseApproval { get; set; }
        public bool AccelerateVesting { get; set; }
        public bool ParticipateInEarnings { get; set; }
        public int AccelerateCalendarYears { get; set; }

        public PlanProvisionOverrideDTO()
        {
            TerminationOverrides = new List<TerminationConfigurationDTO>();
        }
    }
}
