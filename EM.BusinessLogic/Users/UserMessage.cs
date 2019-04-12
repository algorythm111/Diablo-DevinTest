using System;

namespace EM.BusinessLogic.Users
{
    public class UserMessage
    {
        public int EmailId { get; set; }
        public int UserId { get; set; }
        public string Subject { get; set; }
        public string CompanyName { get; set; }
        public string Name { get; set; }
        public string EquityHolderCode { get; set; }
        public string OrderSequenceNumber { get; set; }
        public string ExerciseSequenceNumber { get; set; }
        public DateTime LastUpdate { get; set; }
    }
}
