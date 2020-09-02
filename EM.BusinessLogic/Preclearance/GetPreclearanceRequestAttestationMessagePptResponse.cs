using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class GetPreclearanceRequestAttestationMessagePptResponse : GetPreclearanceRequestsPptResponse
    {
        public PreclearanceRequestAttestationMessage AttestationMessage { get; set; }
    }
}
