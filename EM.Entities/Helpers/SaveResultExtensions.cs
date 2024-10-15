using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public static class SaveResultExtensions
    {
        [Trace]
        public static void AddError(this SaveResult sr, string error)
        {
            sr.Errors.Add(error);
        }

        [Trace]
        public static void MergeResults(this SaveResult sr, ISaveResult mergeResult)
        {
            foreach (var error in mergeResult.Errors)
            {
                sr.Errors.Add(error);
            }
            sr.RecordsChanged += mergeResult.RecordsChanged;

        }
    }
}
