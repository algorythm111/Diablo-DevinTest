using EM.DTO.Documents.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EM.Entities.Documents
{
    [Table("BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION")]
    public partial class BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PARTITION
    {
        public int BatchNo { get; set; }
        
        [Required]
        public int TotalGrants { get; set; }
        
        public int ProcessedGrants { get; set; }
        
        public int PartitionSize { get; set; } = 100;
        
        public DateTime CommitTime { get; set; }

        [ForeignKey("BatchNo")]
        public virtual BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS BS__EMS_Retirement_Eligibility_Batch_Process { get; set; }
    }
}
