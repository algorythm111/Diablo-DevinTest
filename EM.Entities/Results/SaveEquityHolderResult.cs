using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SaveEquityHolderResult : SaveResult, ISaveEquityHolderResult
    {
        public int CreatedEquityHolderId { get; set; }

        public SaveEquityHolderResult()
        {
            Errors = new List<string>();
        }
    }
}
