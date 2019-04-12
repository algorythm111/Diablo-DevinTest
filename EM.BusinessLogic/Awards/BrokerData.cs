using System.Collections.Generic;

namespace EM.BusinessLogic.Awards
{
    public class BrokerData
    {
        public BrokerData()
        {
            BrokerCodes = new List<GeneralCodes>();
        }
        public List<GeneralCodes> BrokerCodes { get; set; }
    }
}