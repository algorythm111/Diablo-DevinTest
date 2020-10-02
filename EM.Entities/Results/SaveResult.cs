
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SaveResult : ISaveResult
    {
        public bool Successful => Errors.Count == 0;
        public bool SuccessfulWithWarnings => Warnings.Count > 0;

        public IList<string> Errors { get; set; }
        public IList<string> Messages { get; set; }
        public IList<string> Warnings { get; set; }
        public int RecordsChanged { get; set; }
        public List<int> CreatedIds { get; set; }

        public SaveResult()
        {
            Errors = new List<string>();
            Messages = new List<string>();
            Warnings = new List<string>();
            CreatedIds = new List<int>();
        }
    }
}
