using EM.BusinessLogic.Interfaces.Results;
using EM.Utilities.Extensions;
using System;
using System.Collections.Generic;

namespace EM.Entities.Results
{
    public class SaveResult<T> : ISaveResult<T>
    {
        public bool Successful => Errors.Count == 0;
        public bool SuccessfulWithWarnings => Warnings.Count > 0;

        public IList<string> Errors { get; set; } = new List<string>();
        public IList<string> Messages { get; set; } = new List<string>();
        public IList<string> Warnings { get; set; } = new List<string>();
        public int RecordsChanged { get; set; }
        public List<T> CreatedIds { get; set; } = new List<T>();

        public SaveResult()
        {
        }

        public SaveResult(int recordsChanged, params T[] createdIds)
        {
            RecordsChanged = recordsChanged;
            CreatedIds.AddRange(createdIds);
        }

        public void Add(ISaveResult<T> saveResult, bool includeCreatedIds = true)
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
