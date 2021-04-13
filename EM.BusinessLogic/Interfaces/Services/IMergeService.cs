using EM.BusinessLogic.Merge;

namespace EM.BusinessLogic.Interfaces.Services
{
    public interface IMergeService
    {
        MergeContext CreateMergeContext();
        MergeContext CreateMergeContext(MergeContextParams mergeContextParams);
    }
}