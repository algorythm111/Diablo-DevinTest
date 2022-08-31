using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Communications
{
    public class NotificationStatus
    {
        public decimal queueid { get; set; }
        public decimal equityholderid { get; set; }
        public string equityholdercode { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string emailaddress { get; set; }
        public string isManualEmail { get; set; }
        public string templateName { get; set; }
        public string notificationType { get; set; }
        public string status { get; set; }
        public DateTime? sendAfter { get; set; }
        public DateTime? queueTimeStamp { get; set; }
        public DateTime? lastModifiedDate { get; set; }
    }
}
