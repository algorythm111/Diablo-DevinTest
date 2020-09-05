using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Common
{
    public class DateSensitiveStrongPrimitive<T>
    {
        public T Value { get; set; }
        public string Identifier { get; set; }
        public DateTime AsOfDate { get; set; }
    }
}
