using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveBankingResetResult : ISaveResult
    {
        List<string> AwardNumberProcessed { get; set; }
        Dictionary<string, List<string>> ProcessingRestrictedAwardErrors { get; set; }
        Dictionary<string, List<string>> ProcessingOptionsErrors { get; set; }
    }
}