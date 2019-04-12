using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SaveIsoGrantPriceResult : SaveResult, ISaveIsoGrantPriceResult
    {
        public SaveIsoGrantPriceResult()
        {
            GrantPrices = new Dictionary<int, decimal>();
        }
        public Dictionary<int, decimal> GrantPrices { get; set; }
    }
}