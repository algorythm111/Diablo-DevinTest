using System;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveEquityHolderResult : ISaveResult
    {
        int CreatedEquityHolderId { get; set; }
    }
}
