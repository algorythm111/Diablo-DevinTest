using EM.BusinessLogic.Analytics.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Analytics
{
    // TODO OutcomeScenario should be inherited from BaseEntity
    public class OutcomeScenario
    {
        public decimal ScenarioId { get; set; }
        public OutcomeScenarioType ScenarioType { get; set; }
        public string ScenarioTypeName { get; set; }
        public decimal? CompanyId { get; set; }
        public decimal? CreateUserId { get; set; }
        public string CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public decimal? ModifyUserId { get; set; }
        public string ModifyUser { get; set; }
        public DateTime? ModifyDate { get; set; }
        public string Name { get; set; }
        public DateTime? ExitDate { get; set; }
        public decimal EnterpriseValue { get; set; }
        public decimal? InvestorBuyInValue { get; set; }
        public IEnumerable<ScenarioAdjustment> ScenarioAdjustmentList { get; set; } = new List<ScenarioAdjustment>();

        /// <summary>
        /// Proposed series included into this outcome scenario
        /// </summary>
        public List<ProposedSeries> Links { get; set; } = new List<ProposedSeries>();

        public decimal? TotalScenarioAdjustments => ScenarioAdjustmentList?.Sum(x => x.AdjustmentAmount);
    }
}
