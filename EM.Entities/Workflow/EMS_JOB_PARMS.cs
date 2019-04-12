using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_PARMS")]
    public partial class EMS_JOB_PARMS
    {
        [Key]
        [Column(Order = 0)]
        public decimal JOBID { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(36)]
        public string PARAMCODE { get; set; }

        [StringLength(200)]
        public string PARAMVALUE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_JOB_QUEUE EMS_JOB_QUEUE { get; set; }
    }
}
