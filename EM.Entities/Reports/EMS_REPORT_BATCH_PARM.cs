using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_BATCH_PARM")]
    public partial class EMS_REPORT_BATCH_PARM
    {
        [Key]
        [Column(Order = 0)]
        public decimal REPORTBATCHSCHEDULEID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string PARAMCODE { get; set; }

        [Required]
        [StringLength(200)]
        public string PARAMVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_REPORT_BATCH_SCHEDULE EMS_REPORT_BATCH_SCHEDULE { get; set; }
    }
}
