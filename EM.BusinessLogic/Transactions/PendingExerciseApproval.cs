using System;

namespace EM.BusinessLogic.Transactions
{
    public class PendingExerciseApproval
    {
        public int WorkflowId { get; set; }
        public int ExerciseId { get; set; }
        public string Participant { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public string GrantNumber { get; set; }
        public DateTime ExerciseDate { get; set; }
        public decimal SharesExercised { get; set; }
        public decimal SameDaySaleShares { get; set; }
        public string ClientExerciseId { get; set; }
        public decimal MarketValue { get; set; }
        public decimal TotalDue { get; set; }
        public decimal NetProceeds => Math.Max(0,MarketValue - TotalDue);
    }
}
