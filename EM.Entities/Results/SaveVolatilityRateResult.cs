using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SaveVolatilityRateResult : SaveResult, ISaveVolatilityRateResult
    {
        public int CreatedSequenceNumber { get; set; }
        public int CreatedVolatilityRateId { get; set; }

        public SaveVolatilityRateResult()
        {
            Errors = new List<string>();
        }
    }
}
