using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CapControls.Interfaces
{
    public interface IReportRequest
    {
        DateTime ReportFromDate { get; set; }
        DateTime ReportToDate { get; set; }
        DateTime ExitDate { get; set; }
        DateTime ClosingDate { get; set; }
        decimal EnterpriseValue { get; set; }
        decimal EnterpriseValueFrom { get; set; }
        decimal EnterpriseValueTo { get; set; }
        int OutcomeScenarioID { get; set; }
        List<int> Investors { get; set; }
        List<int> Securities { get; set; }
        bool IncludeGrossProceeds { get; set; }
        bool Summary { get; set; }
        string IncProfitInterest { get; set; }
        string IncSeedCapital { get; set; }
    }
}
