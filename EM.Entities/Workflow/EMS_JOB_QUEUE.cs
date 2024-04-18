using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_QUEUE")]
    public partial class EMS_JOB_QUEUE
    {
        public EMS_JOB_QUEUE()
        {
            EMS_JOB_PARMS = new HashSet<EMS_JOB_PARMS>();
            EMS_JOB_QUEUE_LOG = new HashSet<EMS_JOB_QUEUE_LOG>();
        }

        [Key]
        public decimal JOBID { get; set; }

        public decimal JOBTYPE { get; set; }

        public decimal JOBPRIORITY { get; set; }

        [Required]
        [StringLength(2)]
        public string JOBSTATUS { get; set; }

        public DateTime JOBSUBMITDATE { get; set; }

        public DateTime? JOBSTARTDATE { get; set; }

        public DateTime? JOBCOMPLETEDATE { get; set; }

        [Required]
        [StringLength(120)]
        public string JOBNAME { get; set; }

        [Required]
        [StringLength(50)]
        public string JOBREQUESTER { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal? BATCHSCHEDULEID { get; set; }

        public decimal? BATCHID { get; set; }

        [StringLength(80)]
        public string BATCHNAME { get; set; }

        public decimal? JOBDEPID { get; set; }

        [Required]
        [StringLength(1)]
        public string JOBDEPIDFLG { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(12)]
        public string SERVICENAME { get; set; }

        [StringLength(60)]
        public string MACHINENAME { get; set; }

        public decimal? USERID { get; set; }

        public decimal? ROLEID { get; set; }

        [StringLength(80)]
        public string JOBCOMPANYNAME { get; set; }

        [StringLength(12)]
        public string JOBCLIENTCOMPANYID { get; set; }

        //Added as part of CEM-28833 - View on Run time and Number of Records (1020) for getting records count in ems_job_queue
        public int? RECORDSPROCESSED { get; set; }

        public virtual EMS_JOB_PRIORITIES EMS_JOB_PRIORITIES { get; set; }

        public virtual ICollection<EMS_JOB_PARMS> EMS_JOB_PARMS { get; set; }

        public virtual EMS_JOB_TYPES EMS_JOB_TYPES { get; set; }

        public virtual EMS_JOB_STATUS_CODES EMS_JOB_STATUS_CODES { get; set; }

        public virtual ICollection<EMS_JOB_QUEUE_LOG> EMS_JOB_QUEUE_LOG { get; set; }
    }
}
