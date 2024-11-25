using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class DividendEquivalentsDataDTO
    {
        public bool EnableResidualCarryForward { get; set; }
        public List<DividendEquivalentDTO> DividendEquivalents { get; set; }
    }
}
