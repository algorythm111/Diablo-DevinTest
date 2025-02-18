using EM.DTO.Plans.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.DTO.BulkAccountingUpdate
{
    public class BulkCancellationExpenseTreatmentUpdateDTO
    {
        public CancellationExpenseTreatment ExpenseTreatment { get; set; }
        public List<long> CancellationIds { get; set; }
    }
}
