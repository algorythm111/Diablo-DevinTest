using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class ConvertSeriesResult : SaveResult, IConvertSeriesResult
    {
        public int ProposedSeriesId { get; set; }

        public ConvertSeriesResult(int proposedSeriesId)
        {
            this.ProposedSeriesId = proposedSeriesId;
        }
    }
}
