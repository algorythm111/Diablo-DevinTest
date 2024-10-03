using EM.BusinessLogic.Plans.Enums;

namespace EM.BusinessLogic.Plans
{
    public class TerminationConfiguration
    {
        public TerminationType TerminationType { get; set; }
        public int TerminationTypeId { get; set; }
        public string TerminationReason { get; set; }
        public TerminationAction TerminationAction { get; set; }
        public TerminationExercisePeriod TerminationExercisePeriod { get; set; }
        public int TerminationExercisePeriodUnits { get; set; }
    }
}
