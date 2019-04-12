using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_TRANSFER_EVENT_LOG")]
    public partial class EMS_TRANSFER_EVENT_LOG
    {
        [Key]
        public decimal TRANSFEREVENTLOGID { get; set; }

        public decimal? TRANSFERQUEUEID { get; set; }

        public decimal EVENTTYPEID { get; set; }

        public decimal? RETRYCOUNT { get; set; }

        public decimal EVENTSTATUSID { get; set; }

        public DateTime? TIMESTAMP { get; set; }

        [StringLength(4000)]
        public string DETAILS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public virtual EMS_EVENT_STATUS EMS_EVENT_STATUS { get; set; }

        public virtual EMS_EVENT_TYPE EMS_EVENT_TYPE { get; set; }

        public virtual EMS_TRANSFER_QUEUE EMS_TRANSFER_QUEUE { get; set; }
    }
}
