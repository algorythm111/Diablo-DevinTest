using System;

namespace EM.BusinessLogic.Common
{
    public class DateSensitivePrimitive
    {
        public string Identifier { get; set; }
        public string Value { get; set; }
        public DateTime AsOfDate { get; set; }
    }
}
