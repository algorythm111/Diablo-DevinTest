using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.DataProcedures;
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
        public List<ProceedSecurities> ProceedsFromOptions;
        public List<ProceedSecurities> ProceedsFromWarrants;
        public List<ProceedSecurities> ProceedsFromPreferredWarrants;
        public List<ProceedSAR> ProceedsFromSAR;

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

        public class ProceedSecurities
        {
            public string ProceedsName { get; set; }
            public decimal Exercisable { get; set; }
            public decimal ExerciseAmount { get; set; }
            public decimal Exercised { get; set; }
            public decimal ExerciseProceeds { get; set; }
        }

        public class ProceedSAR
        {
            public string ProceedsName { get; set; }
            public decimal RightsAvailable { get; set; }
            public decimal RightsExercised { get; set; }
            public decimal RightsAmount { get; set; } //TODO:  Check the column name
            public decimal PayoutsForStockRights { get; set; }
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
            TotalPositiveAdjuments = calcEngine.AdjustmentsObj.TotalPositiveAdjustments;
            TotalNegativeAdjuments = calcEngine.AdjustmentsObj.TotalNegativeAdjustments;
            GetDistributableEquityTable(); //Distributable Equity $
            GetProjectedBalanceOfNonConvertibleDebt(); //Projected Balance of Non-Convertible Debt
            GetCarveOutAdjustmentsToEnterpriseValue(); //Carve Out Adjustments To Enterprise Value
            
            if (!calcEngine.Liquidation) GetPreferredStockAnalysisTable(); //Preferred Stock Analysis
            if (!calcEngine.Liquidation)
            {
                GetPreferredStockDecisionResultsTable(); //Preferred Stock Decision Results
                GetProceedsFromOptionsTable(); //Proceeds from exercisable (OPtions)
                GetProceedsFromWarrantsTable();//Proceeds from exercisable (Warrants)
                GetProceedsFromPreferredWarrantsTable(); //Proceeds from exercisable (PreferredWarrants)
                GetProceedsFromSARTable();//Proceeds from exercisable (SAR)
            }
            else
            {
                //Code for SetUpPSDLE()
            }

            //if (!calcEngine.Liquidation)
                //SetupCSA();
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

        private void GetProceedsFromOptionsTable()
        {
            bool hasOption = (calcEngine.ExercisesOptions.Count != 0);
            if ((!hasOption)) return; // If no options exit
            decimal optExTotal = 0;
            decimal optExDollars = 0;
            decimal optInExDollars = 0;
            if (hasOption)
            {
                foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesOptions)
                {
                    Exercise o = v.Value;
                    ProceedSecurities optionProceeds = new ProceedSecurities();
                    optionProceeds.ProceedsName = "$" + o.Price.ToString() + " Options";
                    optionProceeds.Exercisable = o.Shares;
                    optionProceeds.ExerciseAmount = o.Amount;
                    optExTotal += o.Shares;
                    optExDollars += o.Amount;
                    if (calcEngine.Exercises[o.Price].Include)
                    {
                        optionProceeds.Exercised = o.Shares;
                        optionProceeds.ExerciseProceeds = o.Amount;
                        optInExDollars += o.Amount;
                    }
                    ProceedsFromOptions.Add(optionProceeds);
                }

                if (calcEngine.ExercisesOptions.Count > 0)
                {
                    ProceedSecurities optionProceedsTotal = new ProceedSecurities();
                    optionProceedsTotal.ProceedsName = "TOTAL PROCEEDS";
                    optionProceedsTotal.Exercisable = optExTotal;
                    optionProceedsTotal.ExerciseAmount = optExDollars;
                    optionProceedsTotal.Exercised = calcEngine.ExercisesObj.TotalSharesFromOpt;
                    optionProceedsTotal.ExerciseProceeds = optInExDollars;
                    ProceedsFromOptions.Add(optionProceedsTotal);
                }
            }
        }

        private void GetProceedsFromWarrantsTable()
        {
            bool hasWarrant = (calcEngine.ExercisesWarrants.Count != 0);
            if ((!hasWarrant)) return; // If no warrants exist
            decimal warExTotal = 0;
            decimal warExDollars = 0;
            decimal warInExDollars = 0;
            if (hasWarrant)
            {
                foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesWarrants)
                {
                    Exercise o = v.Value;
                    ProceedSecurities warrantsProceeds = new ProceedSecurities();
                    warrantsProceeds.ProceedsName = "$" + o.Price.ToString() + " Warrants";
                    warrantsProceeds.Exercisable = o.Shares;
                    warrantsProceeds.ExerciseAmount = o.Amount;
                    warExTotal += o.Shares;
                    warExDollars += o.Amount;
                    if (calcEngine.Exercises[o.Price].Include)
                    {
                        warrantsProceeds.Exercised = o.Shares;
                        warrantsProceeds.ExerciseProceeds = o.Amount;
                        warInExDollars += o.Amount;
                    }
                    ProceedsFromWarrants.Add(warrantsProceeds);
                }

                if (calcEngine.ExercisesWarrants.Count > 0)
                {
                    ProceedSecurities warrantProceedsTotal = new ProceedSecurities();
                    warrantProceedsTotal.ProceedsName = "TOTAL PROCEEDS";
                    warrantProceedsTotal.Exercisable = warExTotal;
                    warrantProceedsTotal.ExerciseAmount = warExDollars;
                    warrantProceedsTotal.Exercised = calcEngine.ExercisesObj.TotalSharesFromWar;
                    warrantProceedsTotal.ExerciseProceeds = warInExDollars;
                    ProceedsFromWarrants.Add(warrantProceedsTotal);
                }
            }
        }

        private void GetProceedsFromPreferredWarrantsTable()
        {
            bool hasWarrantPref = (calcEngine.ExercisesObj.WarrantPrefAggList.Count != 0);
            if ((!hasWarrantPref)) return; // If no preferred warrants exist
            decimal warExPrefTotal = 0;
            decimal warExPrefDollars = 0;
            decimal warInExPrefDollars = 0;
            decimal warInExPrefShares = 0;

            if (hasWarrantPref)
            {
                foreach (KeyValuePair<string, Exercise> v in calcEngine.ExercisesObj.WarrantPrefAggList)
                {
                    Exercise o = v.Value;
                    ProceedSecurities warPrefProceeds = new ProceedSecurities();
                    warPrefProceeds.ProceedsName = "$" + o.Price.ToString() + o.ConvertsSeriesName;
                    warPrefProceeds.Exercisable = o.Shares;
                    warPrefProceeds.ExerciseAmount = o.Amount;
                    warExPrefTotal += o.Shares;
                    warExPrefDollars += o.Amount;

                    bool include = false;
                    include = v.Value.Include;

                    if (include)
                    {
                        warPrefProceeds.Exercised = o.Shares;
                        warPrefProceeds.ExerciseProceeds = o.Amount;
                        warInExPrefDollars += o.Amount;
                        warInExPrefShares += o.Shares;
                    }
                    ProceedsFromPreferredWarrants.Add(warPrefProceeds);
                }

                if (calcEngine.ExercisesObj.WarrantPrefAggList.Count > 0)
                {
                    ProceedSecurities warPrefProceedsTotal = new ProceedSecurities();
                    warPrefProceedsTotal.ProceedsName = "TOTAL PROCEEDS";
                    warPrefProceedsTotal.Exercisable = warExPrefTotal;
                    warPrefProceedsTotal.ExerciseAmount = warExPrefDollars;
                    warPrefProceedsTotal.Exercised = warInExPrefShares;
                    warPrefProceedsTotal.ExerciseProceeds = warInExPrefDollars;
                    ProceedsFromPreferredWarrants.Add(warPrefProceedsTotal);
                }
            }           
        }

        private void GetProceedsFromSARTable()
        {
            bool hasSAR = (calcEngine.ExercisesSARS.Count != 0);
            if ((!hasSAR)) return; // If no preferred warrants exist
            decimal sarAvail = 0;
            decimal sarEx = 0;
            decimal sarPay = 0;
            
            if (hasSAR)
            {
                foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesSARS)
                {
                    Exercise o = v.Value;
                    ProceedSAR sarProceeds = new ProceedSAR();
                    sarProceeds.ProceedsName = "$" + o.Price.ToString() + " Rights";
                    sarProceeds.RightsAvailable = o.Rights; 
                    sarProceeds.RightsExercised = o.Price;
                    sarAvail += o.Rights;

                    if (calcEngine.Exercises[o.Price].Include)
                    {
                        sarProceeds.RightsAmount = o.Rights;
                        sarProceeds.PayoutsForStockRights = o.SARTotalCash;
                        sarEx += o.Rights;
                        sarPay += o.SARTotalCash;
                    }
                    ProceedsFromSAR.Add(sarProceeds);
                }

                if (calcEngine.ExercisesSARS.Count > 0)
                {
                    ProceedSAR sarProceedsTotal = new ProceedSAR();
                    sarProceedsTotal.ProceedsName = "TOTAL PAYOUTS";
                    sarProceedsTotal.RightsAvailable = sarAvail;
                    sarProceedsTotal.RightsExercised = sarEx;
                    sarProceedsTotal.PayoutsForStockRights = sarPay;                    
                    ProceedsFromSAR.Add(sarProceedsTotal);
                }
            }
        }

        private void GetProceedsFromConPrefTable()
        {
            bool hasCon = (calcEngine.ExercisesDebt.Count != 0);

            bool hasDebtPref = (calcEngine.ExercisesObj.DebtPrefAggList.Count != 0);

            // If no options, warrants exit
            if ((!hasCon)  && (!hasDebtPref))
                return;
        }
    }
}
