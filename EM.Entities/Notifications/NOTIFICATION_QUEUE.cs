using EM.BusinessLogic.Notifications.Enums;
using EM.Entities.Equityholders;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_QUEUE")]
    public partial class NOTIFICATION_QUEUE
    {
        [Key]
        public decimal QUEUEID { get; set; }

        public decimal TYPETEMPLATEID { get; set; }

        //public decimal? EQUITYHOLDERID { get; set; }

        public decimal QUEUESTATEID { get; set; }

        public DateTime QUEUETIMESTAMP { get; set; }

        public DateTime? COMPLETIONTIMESTAMP { get; set; }

        [StringLength(100)]
        public string NOTIFICATIONID { get; set; }

        public decimal? TRACKINGSTATEID { get; set; }

        public DateTime? TRACKINGSTATEDATETIME { get; set; }

        public DateTime LASTMODDATETIME { get; set; }

        [Required]
        [StringLength(1)]
        public string MANUAL { get; set; }

        public DateTime? SENDAFTER { get; set; }

        //public decimal? TRANSACTIONID { get; set; }

        public NotificationQueueType NotificationQueueType { get; set; }

        public decimal ENTITYID { get; set; }

        //public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual NOTIFICATION_TYPE_TEMPLATE NOTIFICATION_TYPE_TEMPLATE { get; set; }

        public virtual NOTIFICATION_QUEUE_STATE NOTIFICATION_QUEUE_STATE { get; set; }

        public virtual NOTIFICATION_TRACKING_STATE NOTIFICATION_TRACKING_STATE { get; set; }

        public virtual ICollection<NOTIFICATION_QUEUE_EVENT> NOTIFICATION_QUEUE_EVENTS { get; set; }
    }
}
