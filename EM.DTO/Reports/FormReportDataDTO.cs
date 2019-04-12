using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Reports
{
    public class FormReportDataDTO
    {
        public DateTime ExerciseDate { get; set; }
        public decimal MarketPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ShareExercised { get; set; }
        public decimal GrantPrice { get; set; }
        public DateTime GrantDate { get; set; }
        public decimal ExerciseSequenceNo { get; set; }
        public decimal? LookBackEx { get; set; }
    }
}
