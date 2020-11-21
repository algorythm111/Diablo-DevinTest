using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.Interfaces.Persistence;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.CapControls.OutcomeAnalysis
{
    public class OutcomeScenarioReportResult
    {
        private CapTableAnalyticsCalcEngine calcEngine;
        public int CompanyId { get; set; }
        public int ScenarioId { get; set; }
        public OutcomeScenarioForReports Scenario;
        public List<Adjustment> PositiveAdjustments;
        public List<Adjustment> NegativeAdjustments;
        public decimal? TotalPositiveAdjuments;
        public decimal? TotalNegativeAdjuments;
        public Dictionary<string, decimal> DistributableEquityTable;
        public Dictionary<string, decimal> ProjectedBalanceOfNonConvertibleDebtTable;
        public List<CarveOutAdjustment> CarveOutAdjustmentsToEVTable;
        public List<PreferredStockAnalysis> PreferredStockAnalysisTable;
        public List<PreferredStockDecisionResults> PreferredStockDecisionResultsTable;

        public class CarveOutAdjustment
        {
           public string carveOutName { get; set; }
           public string carveOutDescription { get; set; }
           public decimal carveOutAmount { get; set; }
        }

        public class PreferredStockAnalysis
        {
            public string SeriesDisplayName { get; set; }
            public decimal RedemptionDividend { get; set; }
            public decimal RedemptionBasePreference { get; set; }
            public decimal RedemptionTotal { get; set; }
            public decimal LpDividends { get; set; }
            public decimal LpBasePreference { get; set; }
            public decimal LpTotal { get; set; }
            public decimal CcpCommonProrata { get; set; }
            public decimal CcpDividends { get; set; }
            public decimal CcpBasePreference { get; set; }
            public decimal CcpTotal { get; set; }
        }

        public class PreferredStockDecisionResults
        {
            public string SeriesName { get; set; }
            public string OptimalDecision { get; set; }
            public decimal CommonShares { get; set; }
            public decimal Outcome { get; set; }
        }


        public OutcomeScenarioReportResult(int companyId, int scenarioId, IAnalyticsReportRepository capControlsRep)
        {
            CompanyId = companyId;
            ScenarioId = scenarioId;
            calcEngine = new CapTableAnalyticsCalcEngine(companyId, scenarioId, capControlsRep);
            AllClientData clientData = new AllClientData(capControlsRep);
            calcEngine.RunCalc(ScenarioId, clientData);
            PopulateReportData();
        }

        private void PopulateReportData()
        {
            Scenario = calcEngine.Scenario;
            PositiveAdjustments = calcEngine.Adjustments.Where(x => x.AdjustmentType == AdjustmentTypes.Positive && x.Description != "Cap Table Debt").ToList();
            NegativeAdjustments = calcEngine.Adjustments.Where(x => x.AdjustmentType == AdjustmentTypes.Negative && x.Description != "Cap Table Debt").ToList();
            TotalPositiveAdjuments = calcEngine.AdjustmentsObj.TotalPositive;
            TotalNegativeAdjuments = calcEngine.AdjustmentsObj.TotalNegative;
            GetDistributableEquityTable(); //Distributable Equity $
            GetProjectedBalanceOfNonConvertibleDebt(); //Projected Balance of Non-Convertible Debt
            GetCarveOutAdjustmentsToEnterpriseValue(); //Carve Out Adjustments To Enterprise Value
            GetPreferredStockAnalysisTable(); //Preferred Stock Analysis
            GetPreferredStockDecisionResultsTable(); //Preferred Stock Decision Results
        }

        private void GetDistributableEquityTable()
        {
            Dictionary<string, decimal> distributableEquityItems = new Dictionary<string, decimal>();
            distributableEquityItems.Add("Enterprise value", calcEngine.EnterpriseValue);
            distributableEquityItems.Add("Plus Positive Adjustments", calcEngine.AdjustmentsObj.TotalPositiveAdjustments);
            distributableEquityItems.Add("Less Negative Adjustments", calcEngine.AdjustmentsObj.TotalNegativeAdjustmentsNoDebt * -1);
            if (calcEngine.Liquidation)
            {
                distributableEquityItems.Add("Total Proceeds from Preferred Warrants", calcEngine.ExercisesObj.TotalProceedsFromWarPrefInclude);
            }
            else
            {
                if (calcEngine.ExercisesOptions.Count != 0)
                    distributableEquityItems.Add("Plus Proceeds from Common Option Exercise", calcEngine.ExercisesObj.TotalProceedsFromOptInclude);

                if (calcEngine.ExercisesWarrants.Count != 0)
                    distributableEquityItems.Add("Plus Proceeds from Common Warrant Exercise", calcEngine.ExercisesObj.TotalProceedsFromWarInclude);

                if (calcEngine.OutcomesObj.PrefCount != 0)
                    distributableEquityItems.Add("Plus Proceeds from Preferred Warrant Exercise", calcEngine.ExercisesObj.TotalProceedsFromWarPrefInclude);
            }
            if (calcEngine.AdjustmentsObj.TotalNonConDebtBySeries > 0)
                distributableEquityItems.Add("Less Projected Balance of Non-Convertible Debt", calcEngine.AdjustmentsObj.GetNonConDebtAmount() * -1);

            if (calcEngine.AdjustmentsObj.TotalConDebtBySeries > 0)
                distributableEquityItems.Add("Less Projected Balance of Convertible Debt", calcEngine.ExercisesObj.TotalConDebtToPay * -1);

            if (calcEngine.Scenario.CarveOuts.Count > 0)
                distributableEquityItems.Add("Less Management Carve-Out Adjustments", calcEngine.AdjustmentsObj.TotalCarveOut * -1);

            //Total Line
            distributableEquityItems.Add("Distributable Equity $: ", (calcEngine.DistE < 0) ? 0 : calcEngine.DistE);

            DistributableEquityTable = distributableEquityItems;
        }

        //Debt
        private void GetProjectedBalanceOfNonConvertibleDebt()
        {   
            Dictionary<string, decimal> projectedBalOfNonConvDebt = new Dictionary<string, decimal>();
            if (calcEngine.AdjustmentsObj.TotalNonConDebtBySeries > 0)
            {
                foreach(KeyValuePair<int, DebtDetail> nonConDebt in calcEngine.AdjustmentsObj.DebtAggBySeries)
                {
                    DebtDetail item = nonConDebt.Value;
                    if(item.SecIssueType != SecurityIssueTypes.ConDebt)
                    {
                        projectedBalOfNonConvDebt.Add(item.DebtDesc, item.OustandingDebtValue);
                    }
                }
                //Total line
                projectedBalOfNonConvDebt.Add("Total", calcEngine.AdjustmentsObj.GetNonConDebtAmount());
            }
            ProjectedBalanceOfNonConvertibleDebtTable =  projectedBalOfNonConvDebt;            
        }

        private void GetCarveOutAdjustmentsToEnterpriseValue()
        {
            if (calcEngine.Scenario.CarveOuts.Count < 1)
                return;

            //TODO:  check what "Carve-Out Amount" and "Carve-Out Allocation" fields are in FOA.cs
            decimal totalCO = 0;
            decimal totalAlloc = 0;
            foreach (OutcomeScenarioCarveOut co in calcEngine.Scenario.CarveOuts)
            {
                CarveOutAdjustment coAdj = new CarveOutAdjustment();
                coAdj.carveOutName = co.SeriesName;
                coAdj.carveOutDescription = co.CODesc;
                coAdj.carveOutAmount = (calcEngine.Liquidation) ? co.AllocationAmount : co.TotalAdjustment;
                totalCO += co.TotalAdjustment;
                totalAlloc += co.AllocationAmount;
                CarveOutAdjustmentsToEVTable.Add(coAdj);

            }
            //Add Total
            if(calcEngine.Scenario.CarveOuts.Count > 0)
            {
                CarveOutAdjustment coAdjTotal = new CarveOutAdjustment();
                coAdjTotal.carveOutName = "Total";
                coAdjTotal.carveOutAmount = (calcEngine.Liquidation) ? totalAlloc : totalCO;
                CarveOutAdjustmentsToEVTable.Add(coAdjTotal);
            }            
        }

        private void GetPreferredStockAnalysisTable()
        {
            if (calcEngine.OutcomesObj.PrefCount == 0)
                return;

            foreach (KeyValuePair<string, Outcome> v in calcEngine.Outcomes)
            {
                PreferredStockAnalysis psaItem = new PreferredStockAnalysis();
                Outcome o = v.Value;

                if (o.IsPrefered)
                {
                    psaItem.SeriesDisplayName = o.SeriesDisplayName;
                    psaItem.RedemptionDividend = o.RedemptionDividend;
                    psaItem.RedemptionBasePreference = o.RedemptionBasePreference;
                    psaItem.RedemptionTotal = o.RedemptionTotal;
                    psaItem.LpDividends = o.LpDividends;
                    psaItem.LpBasePreference = o.LpBasePreference;
                    psaItem.LpTotal = o.LpTotal;
                    psaItem.CcpCommonProrata = o.CcpCommonProrata;
                    psaItem.CcpDividends = o.CcpDividends;
                    psaItem.CcpBasePreference = o.CcpBasePreference;
                    psaItem.CcpTotal = o.CcpTotal;
                    PreferredStockAnalysisTable.Add(psaItem);
                }
            }
        }

        private void GetPreferredStockDecisionResultsTable()
        {
            bool hasPrefered = (calcEngine.OutcomesObj.PrefCount != 0);
            
            // If no prefered exit
            if ((!hasPrefered)) return;

            if (hasPrefered)
            {
                foreach (KeyValuePair<string, Outcome> v in calcEngine.Outcomes)
                {
                    PreferredStockDecisionResults psdItem = new PreferredStockDecisionResults();
                    Outcome o = v.Value;
                    if (o.IsPrefered)
                    {
                        psdItem.SeriesName = o.SeriesName;
                        psdItem.OptimalDecision = o.CalcChoiceText;
                        psdItem.CommonShares = (o.CalcChoice == CalcChoice.Convert) ? o.OptCommonShares : 0;
                        switch (o.CalcChoice)
                        {
                            case CalcChoice.Convert:
                                psdItem.Outcome = o.OptTotal;
                                break;
                            case CalcChoice.Redeem:
                                psdItem.Outcome = o.RedemptionTotal;
                                break;
                            case CalcChoice.Liquidation:
                                psdItem.Outcome = o.LpTotal;
                                break;
                            case 0:
                                psdItem.Outcome = 0;
                                break;
                        }
                        PreferredStockDecisionResultsTable.Add(psdItem);
                    }
                }

                //Total
                if (calcEngine.Outcomes.Count > 0)
                {
                    PreferredStockDecisionResults psdTotal = new PreferredStockDecisionResults();
                    psdTotal.SeriesName = "TOTAL PREFERRED PAYOUTS";
                    psdTotal.CommonShares = calcEngine.OutcomesObj.TotalOptCommonShares;
                    psdTotal.Outcome = calcEngine.OutcomesObj.TotalOptTotal;
                    PreferredStockDecisionResultsTable.Add(psdTotal);
                }
            }
        }

        private void GetProceedsFromExercisableAndConvertibleSecuritiesTable() // TODO: Finish this and others
        {
            bool hasOption = (calcEngine.ExercisesOptions.Count != 0);
            bool hasWarrant = (calcEngine.ExercisesWarrants.Count != 0);
            bool hasSAR = (calcEngine.ExercisesSARS.Count != 0);
            bool hasCon = (calcEngine.ExercisesDebt.Count != 0);
            bool hasWarrantPref = (calcEngine.ExercisesObj.WarrantPrefAggList.Count != 0);
            bool hasDebtPref = (calcEngine.ExercisesObj.DebtPrefAggList.Count != 0);

            // If no options, warrants exit
            if ((!hasOption) && (!hasWarrant) && (!hasSAR) && (!hasCon) && (!hasWarrantPref) && (!hasDebtPref))
                return;
        }

    }
}
