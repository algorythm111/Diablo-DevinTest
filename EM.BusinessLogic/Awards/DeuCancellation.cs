using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Awards
{
    public class DeuCancellation
    {
        public int Id { get; set; }
        public DateTime RecordDate { get; set; }
        public decimal DividendEquivalentUnits { get; set; }
        public decimal? SequenceNumber { get; set; }
        public List<CancellationSegment> VestingSegments { get; set; }

        public decimal TotalDeusAlreadyCancelled => VestingSegments.Sum(a => a.CancelledShares);
        public decimal TotalDeusCancelled => VestingSegments.Sum(a => a.CancelShares);

        public DeuCancellation()
        {
            VestingSegments = new List<CancellationSegment>();
        }
    }
}