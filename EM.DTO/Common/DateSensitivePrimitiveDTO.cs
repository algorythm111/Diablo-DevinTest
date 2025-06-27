using System;
using System.Collections.Generic;

namespace EM.DTO.Common
{
    public class DateSensitivePrimitiveDTO
    {
        public string Identifier { get; set; }
        public string Value { get; set; }
        public DateTime AsOfDate { get; set; }
    }

    public class ExtendedDateSensitivePrimitiveDTO : DateSensitivePrimitiveDTO
    {
        public List<PropertyItem> CustomData { get; set; }

        public class PropertyItem
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }
    }
}
