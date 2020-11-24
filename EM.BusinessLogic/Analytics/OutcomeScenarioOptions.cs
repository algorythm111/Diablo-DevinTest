using EM.BusinessLogic.Interfaces;
using System.Collections.Generic;

namespace EM.BusinessLogic.Analytics
{
    public class OutcomeScenarioOptions : BaseEntity
    {
        public List<ProposedSeries> ProposedSeries { get; set; } = new List<ProposedSeries>();
    }
}
