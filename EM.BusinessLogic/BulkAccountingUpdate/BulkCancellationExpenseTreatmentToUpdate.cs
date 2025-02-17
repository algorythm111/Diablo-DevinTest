using EM.BusinessLogic.Awards.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.BulkAccountingUpdate
{
    public class BulkCancellationExpenseTreatmentToUpdate
    {
        public ExpenseTreatment? ExpenseTreatment { get; set; }
        public decimal? CancellationId { get; set; }
    }
}
