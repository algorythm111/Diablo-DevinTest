using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Workflow
{
    [Table("EMS_JOB_SCH_EVENT")]
    public partial class EMS_JOB_SCH_EVENT
    {
        [Key]
        public decimal EVENTSCHEDULEID { get; set; }

        public DateTime? NEXTRUNTIME { get; set; }

        [Required]
        [StringLength(1)]
        public string NEXTRUNTIMESPECIFIED { get; set; }

        public DateTime? LASTRUNTIME { get; set; }

        [Required]
        [StringLength(1)]
        public string LASTRUNTIMESPECIFIED { get; set; }

        public DateTime? STARTRUNTIME { get; set; }

        [Required]
        [StringLength(1)]
        public string STARTRUNTIMESPECIFIED { get; set; }

        public DateTime? FINALRUNTIME { get; set; }

        [Required]
        [StringLength(1)]
        public string FINALRUNTIMESPECIFIED { get; set; }

        public decimal FREQUENCYTYPE { get; set; }

        public decimal? DAYOFMONTH { get; set; }

        public decimal? DAYOFQUARTER { get; set; }

        public string[] DAYSOFWEEK { get; set; }

        public DateTime? LASTRUNTIMEMODDATETIME { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_JOB_SCH_FREQUENCY_TYPE EMS_JOB_SCH_FREQUENCY_TYPE { get; set; }
    }
}
