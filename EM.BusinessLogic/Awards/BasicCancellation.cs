using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.Awards
{
    public class BasicCancellation
    {
        public int Id { get; set; }
        public DateTime CancellationDate { get; set; }
        public string ClientSequenceNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public List<CancellationSegment> CancellationSegments { get; set; }

        public BasicCancellation()
        {
            CancellationSegments = new List<CancellationSegment>();
        }
    }
}