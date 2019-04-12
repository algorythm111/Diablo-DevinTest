using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class WarrantPlanExerciseData
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalExerciseKey { get; set; }
        public decimal SharesToExercise { get; set; }
        public decimal ExercisePrice { get; set; }
        public DateTime ExerciseDate { get; set; }
    }
}
