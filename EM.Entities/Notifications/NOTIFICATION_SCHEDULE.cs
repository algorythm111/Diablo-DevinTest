namespace EM.Entities.Notifications
{
    using EM.Entities.Connectors;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("NOTIFICATION_SCHEDULE")]
    public partial class NOTIFICATION_SCHEDULE
    {
        public NOTIFICATION_SCHEDULE() { }

        [Key]
        public decimal NOTIFICATIONSCHEDULEID { get; set; }

        public decimal NOTIFICATIONAUTOMATIONID { get; set; }

        public decimal SCHEDULEID { get; set; }

        public virtual NOTIFICATION_AUTOMATION NOTIFICATION_AUTOMATION { get; set; }

        public virtual EMS_SCHEDULE EMS_SCHEDULE { get; set; }
    }
}
