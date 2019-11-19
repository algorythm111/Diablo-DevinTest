using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public class ChangeLimitOrderResult
    {
        public string ValidationError { get; set; }
        public string FixErrorCode { get; set; }
        public string FixErrorMessage { get; set; }
        public bool Success { get; set; }
    }
}
