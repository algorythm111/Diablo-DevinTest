using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.CapControls
{
    public class Outcomes
    {
        int clientID;
        DateTime closeDate;
        public Dictionary<int, Outcome> OutcomeList { get; set; }
        public Dictionary<string, Outcome> SeriesList { get; set; }
        public Dictionary<string, Outcome> SeriesChoiceList { get; set; }
        public Dictionary<string, Outcome> WarrantBaseList { get; set; }
        public Dictionary<string, Outcome> ConBaseList { get; set; }
        public Dictionary<string, Outcome> WarrantOutcomeList { get; set; }
        public Dictionary<string, Outcome> ConOutcomeList { get; set; }
        public Dictionary<string, Outcome> SeriesOutcomeList { get; }

        public List<Outcome> POCommon { get; set; }
        public List<Outcome> PORestricted { get; set; }

        public decimal TotalLPDividend { get; set; }
        public decimal TotalLPBasePreference { get; set; }
        public decimal TotalLPTotal { get; set; }
        public decimal TotalPayoutAmount { get; set; }
        public decimal TotalRedDividend { get; set; }
        public decimal TotalRedBasePreference { get; set; }
        public decimal TotalRetal { get; set; }
        public decimal TotalCCPDividend { get; set; }
        public decimal TotalCCPBasePreference { get; set; }
        public decimal TotalCCPShares { get; set; }
        public decimal TotalCCPProrata { get; set; }
        public decimal TotalCCPTotal { get; set; }
        public decimal TotalOptCommonShares { get; set; }
        public decimal TotalOptTotal { get; set; }
        public decimal TotalDividendPreferencePayout { get; set; }
        public decimal TotalCommon { get; set; }
        public decimal TotalRestricted { get; set; }
        public decimal TotalSeriesCap { get; set; }
        public decimal TotalStockDivPIK { get; set; }
        public short MaxSeniority { get; set; }
        public int PrefCount { get; }
        public bool HasCap { get; set; }
        public bool HasRestricted { get; set; }
        public bool HasStockDiv { get; set; }
        public int CommonSeriesID { get; set; }
        public int CapTableVersionId { get; set; }
        public string CommonSeriesName { get; set; }
        public decimal CommonCostBasis { get; set; }
        //public AllClientData ClientData { get; set; }
    }
}
