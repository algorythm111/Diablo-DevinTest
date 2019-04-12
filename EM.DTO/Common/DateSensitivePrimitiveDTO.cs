using System;

namespace EM.DTO.Common
{
    public class DateSensitivePrimitiveDTO
    {
        public string Identifier { get; set; }
        public string Value { get; set; }
        public DateTime AsOfDate { get; set; }
    }
}
