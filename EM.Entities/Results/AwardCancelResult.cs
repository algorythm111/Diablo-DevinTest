using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class AwardCancelResult : SaveResult, IAwardCancelResult
    {
        public decimal CancelledShares { get; set; }
        public IAward UpdatedAward { get; set; }
    }
}
