using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class BasicCancellationDTO
    {
        public int Id { get; set; }
        public DateTime CancellationDate { get; set; }
        public string ClientSequenceNumber { get; set; }
        public DateTime EffectiveDate { get; set; }
        public List<CancellationSegmentDTO> CancellationSegments { get; set; }

        public BasicCancellationDTO()
        {
            CancellationSegments = new List<CancellationSegmentDTO>();
        }
    }
}