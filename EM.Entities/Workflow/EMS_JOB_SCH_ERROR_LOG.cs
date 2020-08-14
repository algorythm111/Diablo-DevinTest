using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_SCH_ERROR_LOG")]
    public partial class EMS_JOB_SCH_ERROR_LOG
    {
        [Key]
        public decimal ERRORLOGID { get; set; }

        public decimal EVENTSCHEDULEID { get; set; }

        public decimal USERSCHEDULEID { get; set; }

        [StringLength(4000)]
        public string ERRORMSG { get; set; }

        [StringLength(100)]
        public string ERRORCODE { get; set; }

        public DateTime? RUNTIME { get; set; }

        public decimal? USERID { get; set; }

        [StringLength(1)]
        public string EMAILNOTIFICATION { get; set; }
    }
}
