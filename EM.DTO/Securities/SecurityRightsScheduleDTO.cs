using System;

namespace EM.DTO.Securities
{
    public class SecurityRightsScheduleDTO
    {
        public string ScheduleType { get; set; }  // enum
        public DateTime StartDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public decimal Value { get; set; }
    }
}
