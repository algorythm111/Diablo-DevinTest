using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_BATCH_REPORT_PARAM")]
    public partial class EMS_REPORT_BATCH_REPORT_PARAM
    {
        public decimal REPORTBATCHENTRYID { get; set; }

        [Required]
        [StringLength(50)]
        public string PARAMCODE { get; set; }

        [Required]
        [StringLength(200)]
        public string PARAMVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public string REPORTJSONDATA { get; set; }

        [Key]
        public decimal REPORTBATCHPARAMID { get; set; }

        public virtual EMS_REPORT_BATCH_ENTRY EMS_REPORT_BATCH_ENTRY { get; set; }
    }
}
