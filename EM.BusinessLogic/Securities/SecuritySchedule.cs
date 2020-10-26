using EM.BusinessLogic.Securities.Enums;
using System;

namespace EM.BusinessLogic.Securities
{
    public class SecuritySchedule
    {
        public SecurtiyRightsScheduleType ScheduleType { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal Value { get; set; }
    }
}
