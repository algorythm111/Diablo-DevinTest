using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveIsoGrantPriceResult : ISaveResult
    {
        Dictionary<int, decimal> GrantPrices { get; set; }
    }
}