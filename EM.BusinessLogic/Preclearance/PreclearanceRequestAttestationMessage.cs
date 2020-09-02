using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PreclearanceRequestAttestationMessage
    {
        public int MessageId { get; set; }
        public string Message { get; set; }
        public decimal? DocumentId { get; set; }
        public string DocumentTitle { get; set; }
    }
}
