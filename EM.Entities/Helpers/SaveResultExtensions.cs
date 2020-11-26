using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public static class SaveResultExtensions
    {
        [Transaction]
        public static void AddError(this SaveResult sr, string error)
        {
            sr.Errors.Add(error);
        }

        [Transaction]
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
