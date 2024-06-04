using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Documents
{
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS
    {
        public int BatchNo { get; set; }

        public int RetryNumber { get; set; }

        public int GrantNo { get; set; }

        [MaxLength(4000)]
        public string ErrorDetails { get; set; }

        public DateTime TimeStamp { get; set; }

        [ForeignKey("BatchNo")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_Retirement_Eligibility_Batch_Process { get; set; }
    }
}
