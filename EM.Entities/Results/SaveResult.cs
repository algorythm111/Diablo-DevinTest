using EM.BusinessLogic.Interfaces.Results;
using EM.Utilities.Extensions;
using System.Collections.Generic;

namespace EM.Entities.Results
{
    public class SaveResult : ISaveResult
    {
        public bool Successful => Errors.Count == 0;
        public bool SuccessfulWithWarnings => Warnings.Count > 0;

        public IList<string> Errors { get; set; } = new List<string>();
        public IList<string> Messages { get; set; } = new List<string>();
        public IList<string> Warnings { get; set; } = new List<string>();
        public int RecordsChanged { get; set; }
        public List<int> CreatedIds { get; set; } = new List<int>();

        public SaveResult()
        {
        }

        public SaveResult(int recordsChanged, params int[] createdIds)
        {
            RecordsChanged = recordsChanged;
            createdIds.AddRange(createdIds);
        }

        public void Add(ISaveResult saveResult, bool includeCreatedIds = true)
        {
            Errors.AddRange(saveResult.Errors);
            Warnings.AddRange(saveResult.Warnings);
            Messages.AddRange(saveResult.Messages);
            RecordsChanged += saveResult.RecordsChanged;
            if (includeCreatedIds)
            {
                CreatedIds.AddRange(saveResult.CreatedIds);
            }
        }
    }
}
