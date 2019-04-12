using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Plans
{
    public class PlanProvision
    {
        public AwardType AwardType { get; set; }
        public int ExpirationYears { get; set; }
        public int ExpirationMonths { get; set; }
        public int ExpirationDays { get; set; }
        public bool AllowEarlyExercise { get; set; }
        public bool RequireExerciseApproval { get; set; }
    }
}
