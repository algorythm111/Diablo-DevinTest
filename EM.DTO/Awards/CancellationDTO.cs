using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class CancellationDTO
    {
        public DateTime VestingAsOfdate { get; set; }
        public DateTime CancellationDate { get; set; }
        public DateTime EffectiveDate { get; set; }
        public DateTime RepurchaseLatestDate { get; set; }

        public List<CancellationSegmentDTO> VestingSegments { get; set; }

        public List<DeuCancellationDTO> DeuCancellations { get; set; }

        public CancellationDTO()
        {
            VestingSegments = new  List<CancellationSegmentDTO>();
            DeuCancellations = new  List<DeuCancellationDTO>();
        }
    }
}