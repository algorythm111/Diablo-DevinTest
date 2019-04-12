using System.Collections.Generic;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderBrokerData
    {
        public EquityHolderBrokerData()
        {
            UserCodes = new List<UserCodes>();
        }
        public List<UserCodes> UserCodes { get; set; }
    }
}