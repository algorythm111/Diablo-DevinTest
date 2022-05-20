using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Workflow;

namespace EM.Entities.Reports
{
    [Table("EMS_REPORT_BATCH_SCHEDULE")]
    public partial class EMS_REPORT_BATCH_SCHEDULE
    {
        public EMS_REPORT_BATCH_SCHEDULE()
        {
            EMS_REPORT_BATCH_PARM = new HashSet<EMS_REPORT_BATCH_PARM>();
        }

        [Key]
        public decimal REPORTBATCHSCHEDULEID { get; set; }

        public decimal REPORTBATCHID { get; set; }

        [Required]
        [StringLength(1)]
        public string INTERVAL { get; set; }

        public DateTime? RUNTIME { get; set; }

        [StringLength(100)]
        public string INTERVALTYPE { get; set; }

        [Required]
        [StringLength(50)]
        public string JOBREQUESTER { get; set; }

        [StringLength(1)]
        public string RUNCOMPUTEFVFIRST { get; set; }

        public decimal BATCHPRIORITY { get; set; }

        [Required]
        [StringLength(1)]
        public string POSTEDFLAG { get; set; }

        public DateTime CREATEDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string EXTERNALUSERFLAG { get; set; }

        public decimal? USERID { get; set; }

        public decimal? ROLEID { get; set; }

        [StringLength(1)]
        public string MQMESSAGEFLAG { get; set; }

        [StringLength(1)]
        public string NOTIFYME { get; set; }

        [StringLength(200)]
        public string EMAILADDRESS { get; set; }

        [StringLength(1)]
        public string ISBATCHCOMPLETE { get; set; }

        public decimal? COMPANYID { get; set; }

        public decimal? EVENTSCHEDULEID { get; set; }

        [StringLength(250)]
        public string DESCRIPTION { get; set; }

        public decimal? PERIODTYPE { get; set; }

        public decimal? PERIODCOUNTER { get; set; }

        [StringLength(1)]
        public string STATE { get; set; }

        [StringLength(1)]
        public string FTPFLAG { get; set; }

        public int DELAYBATCHINDAYS { get; set; }

        public virtual EMS_JOB_PRIORITIES EMS_JOB_PRIORITIES { get; set; }

        public virtual EMS_REPORT_BATCH EMS_REPORT_BATCH { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH_PARM> EMS_REPORT_BATCH_PARM { get; set; }
    }
}
