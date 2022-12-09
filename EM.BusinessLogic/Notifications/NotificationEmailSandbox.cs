using System;

namespace EM.BusinessLogic.Notifications
{
    public partial class NotificationEmailSandbox
    {
        public int EmailId { get; set; }

        public DateTimeOffset SentAt { get; set; }

        public string SentFrom { get; set; }

        public string SentTo { get; set; }

        public string EmailBcc { get; set; }

        public string EmailSubject { get; set; }

        public string EmailBody { get; set; }
    }
}
