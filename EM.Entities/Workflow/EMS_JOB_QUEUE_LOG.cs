using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_QUEUE_LOG")]
    public partial class EMS_JOB_QUEUE_LOG
    {
        [Key]
        [Column(Order = 0)]
        public decimal JOBID { get; set; }

        [Key]
        [Column(Order = 1)]
        public decimal TASKTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string TASKSTATUS { get; set; }

        public DateTime TASKSTARTDATE { get; set; }

        public DateTime? TASKENDDATE { get; set; }

        [StringLength(3000)]
        public string MSG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_JOB_QUEUE EMS_JOB_QUEUE { get; set; }
    }
}
