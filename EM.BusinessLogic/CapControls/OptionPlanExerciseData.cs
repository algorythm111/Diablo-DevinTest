using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class OptionPlanExerciseData
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalExerciseKey { get; set; }
        public decimal SharesToExercise { get; set; }
        public decimal ExercisePrice { get; set; }
        public DateTime ExerciseDate { get; set; }
        public int SharesGranted { get; set; }
        //shares cancelled
        public int ShrsCan { get; set; }
    }
}
