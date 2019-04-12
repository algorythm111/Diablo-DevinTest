namespace EM.DTO.Plans
{
    public class PlanProvisionDTO
    {
        public string AwardType { get; set; } // enum
        public int ExpirationYears { get; set; }
        public int ExpirationMonths { get; set; }
        public int ExpirationDays { get; set; }
        public bool AllowEarlyExercise { get; set; }
        public bool RequireExerciseApproval { get; set; }
    }
}
