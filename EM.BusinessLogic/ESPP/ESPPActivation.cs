using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPActivation : BaseEntity
    {
        public List<ESPPActivationResult> Result { get; set; }
        public List<ESPPActivationRefund> Refund { get; set; }
       
    }
}
