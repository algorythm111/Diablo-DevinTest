using System;
using System.Collections.Generic;

namespace EM.DTO.Analytics
{
    public class OutcomeScenarioDTO
    {
        public decimal ScenarioId { get; set; }
        public int ScenarioType { get; set; }
        public string ScenarioTypeName { get; set; }
        public decimal CompanyId { get; set; }
        public decimal CreateUserId { get; set; }
        public string CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public decimal ModifyUserId { get; set; }
        public string ModifyUser { get; set; }
        public DateTime? ModifyDate { get; set; }
        public string Name { get; set; }
        public DateTime? ExitDate { get; set; }
        public decimal EnterpriseValue { get; set; }
        public decimal? InvestorBuyInValue { get; set; }
        public IEnumerable<ScenarioAdjustmentDTO> ScenarioAdjustmentList { get; set; }
        public IEnumerable<ProposedSeriesDTO> Links { get; set; }
    }
}
