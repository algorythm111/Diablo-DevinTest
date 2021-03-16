using EM.BusinessLogic.Analytics.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Analytics
{
    public class ProposedSeries : BaseEntity
    {
        public string Name { get; set; }
        public int OriginalId { get; set; }

        public ProposedSeriesType ProposedSeriesType { get; set; }
    }
}
