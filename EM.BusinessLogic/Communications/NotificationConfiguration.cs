namespace EM.BusinessLogic.Communications
{
    public class NotificationConfiguration
    {
        public string Description { get; set; }

        /// <summary>
        /// <c>true</c> if automation is enabled for the associated notification type; otherwise
        /// <c>false</c>.
        /// </summary>
        public bool Enabled { get; set; }

        public string Label { get; set; }

        /// <summary>
        /// The primary key of the associated <c>NOTIFICATION_TYPE</c> record.
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// The primary key of the associated <c>NOTIFICATION_TYPE_TEMPLATE</c> record.
        /// </summary>
        public int TypeTemplateId { get; set; }
    }
}