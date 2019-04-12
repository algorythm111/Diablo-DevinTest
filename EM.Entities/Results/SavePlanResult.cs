using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SavePlanResult : SaveResult,ISavePlanResult
    {
        public int CreatedSequenceNumber { get; set; }
        public int CreatedPlanId { get; set; }

        public SavePlanResult()
        {
            Errors = new List<string>();
        }
    }
}
