using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPActivationResult : BaseEntity
    {
        
        public string Desc { get; set; }
        public int Cnt { get; set; }
    }
}
