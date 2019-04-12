namespace EM.DTO.Plans
{
    public class TerminationConfigurationDTO
    {
        public string TerminationType { get; set; } // enum
        public string TerminationAction { get; set; } // enum
        public string TerminationExercisePeriod { get; set; } // enum
        public int TerminationExercisePeriodUnits { get; set; }
    }
}
