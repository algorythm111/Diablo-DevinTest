using EM.BusinessLogic.Merge;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IMergeService
    {
        MergeContext CreateMergeContext();
        MergeContext CreateMergeContext(MergeContextParams mergeContextParams);
        IList<MergeTagInfo> GetMergeTagInfos();
    }
}