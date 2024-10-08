namespace EM.DTO.Plans
{
    public class TerminationConfigurationDTO
    {
        //public string TerminationType { get; set; } // enum
        public int TerminationTypeId { get; set; }
        public string TerminationReason { get; set; }
        public string TerminationAction { get; set; } // enum
        public string TerminationExercisePeriod { get; set; } // enum
        public int TerminationExercisePeriodUnits { get; set; }
    }
}
