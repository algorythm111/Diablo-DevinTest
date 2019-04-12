using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Reports;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_PRIORITIES")]
    public partial class EMS_JOB_PRIORITIES
    {
        public EMS_JOB_PRIORITIES()
        {
            EMS_JOB_QUEUE = new HashSet<EMS_JOB_QUEUE>();
            EMS_REPORT_BATCH_SCHEDULE = new HashSet<EMS_REPORT_BATCH_SCHEDULE>();
        }

        [Key]
        public decimal JOBPRIORITY { get; set; }

        [Required]
        [StringLength(60)]
        public string JOBPRIORITYDESCR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_JOB_QUEUE> EMS_JOB_QUEUE { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_SCHEDULE> EMS_REPORT_BATCH_SCHEDULE { get; set; }
    }
}
