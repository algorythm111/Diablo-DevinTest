using EM.BusinessLogic.Notifications.Enums;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Notifications
{
    [Table("NOTIFICATION_GROUP")]
    public partial class NOTIFICATION_GROUP
    {
        [Key]
        public decimal NOTIFICATIONGROUPID { get; set; }

        [Required]
        [StringLength(25)]
        public string NOTIFICATIONGROUPCODE { get; set; }

        [StringLength(500)]
        public string DESCRIPTION { get; set; }

        public NotificationGroupType NotificationGroupType { get; set; }

        public decimal? ENTITYID { get; set; }

        public virtual ICollection<NOTIFICATION_TYPE_GROUP> NOTIFICATION_TYPE_GROUPS { get; set; }
    }
}
