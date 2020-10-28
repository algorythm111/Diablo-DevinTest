using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PreclearanceAttestionRequest
    {
        public string AttestationMessage { get; set; }
        public int? documentId { get; set; }
    }
}
