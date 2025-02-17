using System;
using System.Collections.Generic;
using System.Text;

namespace EM.DTO.BulkAccountingUpdate
{
    public class BulkCancellationExpenseTreatmentUpdateDTO
    {
        public string ExpenseTreatment { get; set; }
        public List<long> AwardIds { get; set; }
        public List<long> OptionIds { get; set; }
        public decimal CancellationId { get; set; }
    }
}
