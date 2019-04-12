using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SaveBankingResetResult : SaveResult, ISaveBankingResetResult
    {
        public SaveBankingResetResult()
        {
            AwardNumberProcessed = new List<string>();
            ProcessingRestrictedAwardErrors = new Dictionary<string, List<string>>();
            ProcessingOptionsErrors = new Dictionary<string, List<string>>();
        }
        public List<string> AwardNumberProcessed { get; set; }
        public Dictionary<string, List<string>> ProcessingRestrictedAwardErrors { get; set; }
        public Dictionary<string, List<string>> ProcessingOptionsErrors { get; set; }
    }
}