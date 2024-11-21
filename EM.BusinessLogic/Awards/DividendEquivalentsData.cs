using System.Collections.Generic;

namespace EM.BusinessLogic.Awards
{
    public class DividendEquivalentsData
    {
        public bool EnableResidualCarryForward { get;set; }
        public List<DividendEquivalent> DividendEquivalents { get; set; }
    }
}
