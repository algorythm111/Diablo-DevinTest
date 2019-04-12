using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface IAwardCancelResult : ISaveResult
    {
        decimal CancelledShares { get; set; }
        IAward UpdatedAward { get; set; }
    }
}
