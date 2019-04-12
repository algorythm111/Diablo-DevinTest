using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_STATUS_CODES")]
    public partial class EMS_JOB_STATUS_CODES
    {
        public EMS_JOB_STATUS_CODES()
        {
            EMS_JOB_QUEUE = new HashSet<EMS_JOB_QUEUE>();
        }

        [Key]
        [StringLength(2)]
        public string JOBSTATUS { get; set; }

        [Required]
        [StringLength(80)]
        public string JOBSTATUSDESCR { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual ICollection<EMS_JOB_QUEUE> EMS_JOB_QUEUE { get; set; }
    }
}
