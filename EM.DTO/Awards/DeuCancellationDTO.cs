using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class DeuCancellationDTO
    {
        public int Id { get; set; }
        public DateTime RecordDate { get; set; }
        public decimal DividendEquivalentUnits { get; set; }
        public decimal? SequenceNumber { get; set; }
        public List<CancellationSegmentDTO> VestingSegments { get; set; }

        public DeuCancellationDTO()
        {
            VestingSegments = new List<CancellationSegmentDTO>();
        }
    }
}