using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Exercises.Queries
{
    public class StockOptionExerciseQuery
    {
        public int Id { get; set; }
        public string TransactionTypeString { get; set; }
        public string Status { get; set; }
        public DateTime? ExerciseDate { get; set; }
        public int SharesExercised { get; set; }
        public int ExerciseSequenceNo { get; set; }
    }
}
