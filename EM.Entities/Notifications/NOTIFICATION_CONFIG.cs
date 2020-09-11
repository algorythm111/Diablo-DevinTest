using System;

namespace EM.Entities.Notifications
{
    public partial class NOTIFICATION_CONFIG
    {
        public decimal COMPANYID { get; set; }
        public decimal NOTIFICATIONCONFIGNAMEID { get; set; }
        public string VALUE { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual NOTIFICATION_CONFIG_NAME NOTIFICATION_CONFIG_NAME { get; set; }
    }
}
