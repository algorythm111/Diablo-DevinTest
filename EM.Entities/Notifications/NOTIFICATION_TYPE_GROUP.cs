namespace EM.Entities.Notifications
{
    public partial class NOTIFICATION_TYPE_GROUP
    {
        public decimal TYPIEID { get; set; }
        public decimal NOTIFICATIONGROUPID { get; set; }

        public virtual NOTIFICATION_TYPE NOTIFICATION_TYPE { get; set; }
        public virtual NOTIFICATION_GROUP NOTIFICATION_GROUP { get; set; }
    }
}
