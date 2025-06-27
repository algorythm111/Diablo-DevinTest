using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Common
{
    public class DateSensitivePrimitive
    {
        public string Identifier { get; set; }
        public string Value { get; set; }
        public DateTime AsOfDate { get; set; }
    }

    public class ExtendedDateSensitivePrimitive : DateSensitivePrimitive
    {
        public List<PropertyItem> CustomData { get; set; }

        public class PropertyItem
        {
            public string Name { get; set; }
            public string Value { get; set; }
        }
    }
}
