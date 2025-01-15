using EM.Entities.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Connectors
{
    [Table("EMS_TRANSFER_EDIT_QUEUE")]
    public partial class EMS_TRANSFER_EDIT_QUEUE
    {
        [Key]
        public decimal TRANSFEREDITQUEUEID { get; set; }

        public decimal TRANSFERQUEUEID { get; set; }

        public decimal? REQUESTEDBY { get; set; }

        public decimal STATEID { get; set; }

        public DateTime? BEGINDATETIME { get; set; }

        public DateTime? ENDDATETIME { get; set; }

        public DateTime QUEUETIMESTAMP { get; set; }

        [Required]
        [StringLength(1)]
        public string REQUESTTYPE { get; set; }

        public virtual EMS_TRANSFER_QUEUE EMS_TRANSFER_QUEUE { get; set; }

        public virtual BS__EMS_USER BS__EMS_USER_REQUESTEDBY { get; set; }

        public virtual EMS_TRANSFER_QUEUE_STATE EMS_TRANSFER_QUEUE_STATE { get; set; }
    }
}
