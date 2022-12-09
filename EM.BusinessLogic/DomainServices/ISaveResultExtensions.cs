using EM.BusinessLogic.Interfaces.Results;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.DomainServices
{
    public static class ISaveResultExtensions
    {
        public static ISaveResult Add(this ISaveResult saveResult, ISaveResult other)
        {
            if (saveResult == null) throw new ArgumentNullException(nameof(saveResult));
            if (other == null) throw new ArgumentNullException(nameof(other));

            saveResult.RecordsChanged += other.RecordsChanged;
            saveResult.CreatedIds = Concat(saveResult.CreatedIds, other.CreatedIds);
            saveResult.Errors = Concat(saveResult.Errors, other.Errors);
            saveResult.Warnings = Concat(saveResult.Warnings, other.Warnings);
            saveResult.Messages = Concat(saveResult.Messages, other.Messages);

            return saveResult;
        }

        private static List<T> Concat<T>(IList<T> target, IList<T> source)
        {
            if (target == null && source == null) return null;
            return (target ?? new List<T>()).Concat(source ?? new List<T>()).ToList();
        }
    }
}
