using System;

namespace EM.BusinessLogic.Communications
{
    public class NotificationStatus
    {
        public decimal QueueId { get; set; }
        public decimal Equityholderid { get; set; }
        public string EquityHolderCode { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string IsManualEmail { get; set; }
        public string TemplateName { get; set; }
        public string NotificationType { get; set; }
        public string Status { get; set; }
        public DateTime? SendAfter { get; set; }
        public DateTime? QueueTimeStamp { get; set; }
        public DateTime? LastModifiedDate { get; set; }
    }
}
