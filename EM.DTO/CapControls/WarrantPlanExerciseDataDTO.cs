using System;

namespace EM.DTO.CapControls
{
    public class WarrantPlanExerciseDataDTO
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalExerciseKey { get; set; }
        public decimal SharesToExercise { get; set; }
        public decimal ExercisePrice { get; set; }
        public DateTime ExerciseDate { get; set; }
    }
}
