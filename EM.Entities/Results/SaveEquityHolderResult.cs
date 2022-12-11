using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;

namespace EM.Entities.Results
{
    public class SaveEquityHolderResult : SaveResult, ISaveEquityHolderResult
    {
        public int CreatedEquityHolderId { get; set; }
        public IList<Tuple<int, int>> Beneficiaries { get; set; } = new List<Tuple<int, int>>();

        public SaveEquityHolderResult()
        {
            Errors = new List<string>();
        }
    }
}
