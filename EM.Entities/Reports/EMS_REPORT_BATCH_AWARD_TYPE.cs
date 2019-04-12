using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_BATCH_AWARD_TYPE")]
    public partial class EMS_REPORT_BATCH_AWARD_TYPE
    {
        [Key]
        [Column(Order = 0)]
        public decimal REPORTBATCHENTRYID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(20)]
        public string AWARDTYPECODE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_REPORT_BATCH_ENTRY EMS_REPORT_BATCH_ENTRY { get; set; }
    }
}
