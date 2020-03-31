using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Integrations
{
    [Table("EMS_INTG_EVENT_LOG")]
    public partial class EMS_INTG_EVENT_LOG
    {
        [Key]
        public decimal EVENTID { get; set; }

        public decimal INTGID { get; set; }

        [StringLength(100)]
        public string RUNID { get; set; }

        [StringLength(500)]
        public string DATASETNAME { get; set; }

        public DateTime? TIMESTAMP { get; set; }

        [StringLength(100)]
        public string STEP { get; set; }

        [StringLength(50)]
        public string STATUS { get; set; }

        [StringLength(4000)]
        public string MESSAGE { get; set; }

        public string DETAILS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_INTG EMS_INTG { get; set; }

        public virtual EMS_INTG_LOG_STATUS EMS_INTG_LOG_STATUS { get; set; }
    }
}
