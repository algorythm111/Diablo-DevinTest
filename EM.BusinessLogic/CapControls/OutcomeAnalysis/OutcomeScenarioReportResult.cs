using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.Interfaces.Persistence;
using System;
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
        //public Dictionary<string, decimal> ProjectedBalanceOfNonConvertibleDebtTable;
        public List<CarveOutAdjustment> CarveOutAdjustmentsToEVTable;
        public List<PreferredStockAnalysis> PreferredStockAnalysisTable;
        public List<PreferredStockDecisionResults> PreferredStockDecisionResultsTable;
        public List<ProceedSecurities> ProceedsFromOptions;
        public List<ProceedSecurities> ProceedsFromWarrants;
        public List<ProceedSecurities> ProceedsFromPreferredWarrants;
        public List<ProceedSAR> ProceedsFromSAR;
        public List<ProceedConvertibleDebt> ProceedsFromDebt;
        public List<PrefStockDecisionResultsForLiquidation> PSDForLiquidation;
        public List<TotalCommonAfterConversion> CSATotalCommonAfterConversions;
        public List<TotalAmountAvailableToCommon> CSATotalAmountAvailableToCommon;
        public bool IsAPFAppliedOnAnyExercise { get; set; }
        public decimal PricePerCommonShare;
        private decimal conSharesIn = 0;
        private decimal sarPay = 0;
        private decimal TotalConvDebtToPay = 0M;

        public class CarveOutAdjustment
        {
            public string carveOutName { get; set; }
            public string carveOutDescription { get; set; }
            public decimal carveOutAmount { get; set; }
            public decimal carveOutAllocation { get; set; }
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
            public decimal? CappedTotal { get; set; }
        }

        public class PreferredStockDecisionResults
        {
            public string SeriesName { get; set; }
            public string OptimalDecision { get; set; }
            public decimal CommonShares { get; set; }
            public decimal Outcome { get; set; }
        }

        public class PrefStockDecisionResultsForLiquidation
        {
            public string SeriesName { get; set; }
            public string Seniority { get; set; }
            public string OptimalDecision { get; set; }
            public decimal TotalPrefDividends { get; set; }
            public decimal TotalPrefPreferences { get; set; }
            public decimal TotalPrefTotal { get; set; }
            public decimal AllocatedPrefDividends { get; set; }
            public decimal AllocatedPrefPreferences { get; set; }
            public decimal AllocatedPrefPaid { get; set; }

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

        public class ProceedConvertibleDebt
        {
            public string ProceedsName { get; set; }
            public decimal OutstandingConvDebt { get; set; }
            public decimal DebtAvailabletoConvert { get; set; }
            public decimal AsIfConverted { get; set; }
            public decimal SharesToConvert { get; set; }
            public decimal ConversionProceeds { get; set; }
            public decimal RemainingDebt { get; set; }
        }

        //Common Stock Analysis Section
        public class TotalCommonAfterConversion
        {
            public string Description { get; set; }
            public decimal Shares { get; set; }
            public decimal Amount { get; set; }
        }

        public class TotalAmountAvailableToCommon
        {
            public string Description { get; set; }
            public decimal Amount { get; set; }
        }

        public OutcomeScenarioReportResult() { }

        public OutcomeScenarioReportResult(int companyId, int scenarioId, char piuFilterValue, ICapControlsRepository capControlsRep)
        {
            CompanyId = companyId;
            ScenarioId = scenarioId;
            calcEngine = new CapTableAnalyticsCalcEngine(companyId, scenarioId, capControlsRep);
            var clientData = new AllClientData(companyId,capControlsRep);
            clientData.scenarioIdForReport = scenarioId;
            clientData.includePIUFilterValue = piuFilterValue;
            clientData.PullData(typeof(CapTableAnalyticsCalcEngine));
            calcEngine.RunCalc(ScenarioId, clientData);
            PopulateReportData();
        }

        public OutcomeScenarioReportResult(int companyId, decimal enterpriseValue, DateTime exitDate, char piuFilterValue, ICapControlsRepository capControlsRep)
        {
            CompanyId = companyId;
            //ScenarioId = scenarioId;
            calcEngine = new CapTableAnalyticsCalcEngine(companyId, -99, capControlsRep);
            var clientData = new AllClientData(companyId, capControlsRep);
            calcEngine.Scenario = new OutcomeScenarioForReports(companyId, -99, false, clientData);
            calcEngine.Scenario.CloseDate = exitDate;
            calcEngine.Scenario.EnterpriseValue = enterpriseValue;
            clientData.scenarioIdForReport = 0;
            clientData.exitDateForReport = exitDate;
            clientData.includePIUFilterValue = piuFilterValue;
            clientData.PullData(typeof(CapTableAnalyticsCalcEngine));
            calcEngine.RunCalc(-99, clientData);
            PopulateReportData();
        }

        private void PopulateReportData()
        {
            Scenario = calcEngine.Scenario;
            PositiveAdjustments = calcEngine.Adjustments.Where(x => x.AdjustmentType == AdjustmentTypes.Positive && x.Description != "Cap Table Debt").ToList();
            NegativeAdjustments = calcEngine.Adjustments.Where(x => x.AdjustmentType == AdjustmentTypes.Negative && x.Description != "Cap Table Debt").ToList();
            TotalPositiveAdjuments = calcEngine.AdjustmentsObj.TotalPositiveAdjustments;
            TotalNegativeAdjuments = calcEngine.AdjustmentsObj.TotalNegativeAdjustments;
            //GetProjectedBalanceOfNonConvertibleDebt(); //Projected Balance of Non-Convertible Debt
            GetCarveOutAdjustmentsToEnterpriseValue(); //Carve Out Adjustments To Enterprise Value

            if (!calcEngine.Liquidation)
            {
                GetPreferredStockAnalysisTable(); //Preferred Stock Analysis
                GetPreferredStockDecisionResultsTable(); //Preferred Stock Decision Results
                GetProceedsFromOptionsTable(); //Proceeds from exercisable (OPtions)
                GetProceedsFromWarrantsTable();//Proceeds from exercisable (Warrants)
                GetProceedsFromPreferredWarrantsTable(false); //Proceeds from exercisable (PreferredWarrants)
                GetProceedsFromSARTable();//Proceeds from exercisable (SAR)
                ProceedsFromDebt = new List<ProceedConvertibleDebt>();
                GetProceedsFromDebtTable(false, false); //"Common Convertible Debt" Proceeds
                GetProceedsFromDebtTable(true, false); //"Preferred Convertible Debt" Proceeds
                GetCSATotalCommonAfterConversionsTable();
                GetCSATotalAmountAvailableTable();
                PricePerCommonShare = calcEngine.PricePerCommonShare;
            }
            else
            {
                GetPreferredStockDecisionResultsForLiquidationTable();
                if (calcEngine.ExercisesObj.WarrantPrefAggList.Count > 0)
                {
                    GetProceedsFromPreferredWarrantsTable(true);
                }
                if (calcEngine.ExercisesObj.DebtPrefAggList.Count > 0)
                {
                    ProceedsFromDebt = new List<ProceedConvertibleDebt>();
                    GetProceedsFromDebtTable(true, true);
                }
                //If Liquidation, the below text is shown in CC
                // "Since liquidation preferences were greater than or equal to the enterprise value, 
                //any options and common warrants are out of the money, and common stock is worthless.";
            }
            GetDistributableEquityTable(); //Distributable Equity $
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
                distributableEquityItems.Add("Less Projected Balance of Convertible Debt", TotalConvDebtToPay * -1);

            if (calcEngine.Scenario.CarveOuts.Count > 0)
                distributableEquityItems.Add("Less Management Carve-Out Adjustments", calcEngine.AdjustmentsObj.TotalCarveOut * -1);

            //Total Line
            distributableEquityItems.Add("Distributable Equity : ", (calcEngine.DistE < 0) ? 0 : calcEngine.DistE);

            DistributableEquityTable = distributableEquityItems;
        }

        //Debt
        //private void GetProjectedBalanceOfNonConvertibleDebt()
        //{
        //    Dictionary<string, decimal> projectedBalOfNonConvDebt = new Dictionary<string, decimal>();
        //    if (calcEngine.AdjustmentsObj.TotalNonConDebtBySeries > 0)
        //    {
        //        foreach (KeyValuePair<int, DebtDetail> nonConDebt in calcEngine.AdjustmentsObj.DebtAggBySeries)
        //        {
        //            DebtDetail item = nonConDebt.Value;
        //            if (item.SecIssueType != SecurityIssueTypes.ConDebt)
        //            {
        //                projectedBalOfNonConvDebt.Add(item.DebtDesc, item.OustandingDebtValue);
        //            }
        //        }
        //        //Total line
        //        projectedBalOfNonConvDebt.Add("Total", calcEngine.AdjustmentsObj.GetNonConDebtAmount());
        //    }
        //    ProjectedBalanceOfNonConvertibleDebtTable = projectedBalOfNonConvDebt;
        //}

        private void GetCarveOutAdjustmentsToEnterpriseValue()
        {
            if (calcEngine.Scenario.CarveOuts.Count < 1)
                return;

            //TODO:  check what "Carve-Out Amount" and "Carve-Out Allocation" fields are in FOA.cs
            CarveOutAdjustmentsToEVTable = new List<CarveOutAdjustment>();
            decimal totalCO = 0;
            decimal totalAlloc = 0;
            foreach (OutcomeScenarioCarveOut co in calcEngine.Scenario.CarveOuts)
            {
                CarveOutAdjustment coAdj = new CarveOutAdjustment();
                coAdj.carveOutName = co.SeriesName;
                coAdj.carveOutDescription = co.CODesc;
                coAdj.carveOutAmount = co.TotalAdjustment;
                coAdj.carveOutAllocation = (calcEngine.Liquidation) ? co.AllocationAmount : co.TotalAdjustment;
                totalCO += co.TotalAdjustment;
                totalAlloc += co.AllocationAmount;
                CarveOutAdjustmentsToEVTable.Add(coAdj);

            }
            //Add Total
            if (calcEngine.Scenario.CarveOuts.Count > 0)
            {
                CarveOutAdjustment coAdjTotal = new CarveOutAdjustment();
                coAdjTotal.carveOutName = "Total";
                coAdjTotal.carveOutAmount = totalCO;
                coAdjTotal.carveOutAllocation = (calcEngine.Liquidation) ? totalAlloc : totalCO;
                CarveOutAdjustmentsToEVTable.Add(coAdjTotal);
            }
        }

        private void GetPreferredStockAnalysisTable()
        {
            if (calcEngine.OutcomesObj.PrefCount == 0)
                return;

            PreferredStockAnalysisTable = new List<PreferredStockAnalysis>();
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
                    if (calcEngine.OutcomesObj.HasCap)
                    {
                        psaItem.CappedTotal = o.SeriesCap;
                    }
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
                PreferredStockDecisionResultsTable = new List<PreferredStockDecisionResults>();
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

        private void GetPreferredStockDecisionResultsForLiquidationTable()
        {
            decimal poDividendTotal = 0;
            decimal poPrefTotal = 0;
            decimal poTotal = 0;

            decimal odTotal = 0;
            decimal odDividendTotal = 0;
            decimal odBaseTotal = 0;
            PSDForLiquidation = new List<PrefStockDecisionResultsForLiquidation>();
            for (int i = 1; i < calcEngine.OutcomesObj.MaxSeniority + 1; i++)
            {
                foreach (KeyValuePair<string, Outcome> v in calcEngine.Outcomes)
                {
                    Outcome o = v.Value;
                    if ((o.IsPrefered) && (o.Seniority == i))
                    {
                        PrefStockDecisionResultsForLiquidation psdLiq = new PrefStockDecisionResultsForLiquidation();
                        psdLiq.SeriesName = o.SeriesDisplayName; ;
                        psdLiq.Seniority = o.SeniorityDesc;
                        if (o.LiquidationDecision == OptDecision.Liquidation)
                            psdLiq.OptimalDecision = "Liquidation";
                        else if (o.LiquidationDecision == OptDecision.Redemption)
                            psdLiq.OptimalDecision = "Redemption";
                        else if (o.LiquidationDecision == OptDecision.ProRata)
                            psdLiq.OptimalDecision = "Allocated Pro-Rata";
                        else
                            psdLiq.OptimalDecision = "Out of the Money";

                        bool redemption = (o.RedemptionTotal >= o.LpTotal);
                        odDividendTotal += (redemption) ? o.RedemptionDividend : o.LpDividends;
                        psdLiq.TotalPrefDividends = (redemption) ? o.RedemptionDividend : o.LpDividends;

                        odBaseTotal += (redemption) ? o.RedemptionBasePreference : o.LpBasePreference;
                        psdLiq.TotalPrefPreferences = (redemption) ? o.RedemptionBasePreference : o.LpBasePreference;

                        odTotal += (redemption) ? o.RedemptionTotal : o.LpTotal;
                        psdLiq.TotalPrefTotal = (redemption) ? o.RedemptionTotal : o.LpTotal;

                        if ((o.LiquidationDecision == OptDecision.Liquidation) || (o.LiquidationDecision == OptDecision.Redemption))
                        {
                            // lp Dividend
                            psdLiq.AllocatedPrefDividends = o.PoDividend;
                            poDividendTotal += o.PoDividend;

                            // Lp Base Pref
                            psdLiq.AllocatedPrefPreferences = o.PoPreference;
                            poPrefTotal += o.PoPreference;
                        }

                        psdLiq.AllocatedPrefPaid = o.PoTotal;
                        poTotal += o.PoTotal;

                        PSDForLiquidation.Add(psdLiq);
                    }
                }
            }
            // Handle remainder from allocation
            decimal curTAEV = calcEngine.TAEV;
            curTAEV = calcEngine.DistE;

            if (Math.Round(curTAEV, 0) > Math.Round(poTotal, 0))
            {
                PrefStockDecisionResultsForLiquidation psdUnallocated = new PrefStockDecisionResultsForLiquidation();
                psdUnallocated.SeriesName = "Unallocated";
                psdUnallocated.AllocatedPrefPaid = curTAEV - poTotal;
                poTotal += curTAEV - poTotal;
                PSDForLiquidation.Add(psdUnallocated);
            }

            if (PSDForLiquidation.Count > 0)
            {
                PrefStockDecisionResultsForLiquidation psdTotal = new PrefStockDecisionResultsForLiquidation();
                psdTotal.SeriesName = "TOTAL PREFERRED PAYOUTS";
                psdTotal.TotalPrefDividends = odDividendTotal;
                psdTotal.TotalPrefPreferences = odBaseTotal;
                psdTotal.TotalPrefTotal = odTotal;
                psdTotal.AllocatedPrefPaid = poTotal;
                PSDForLiquidation.Add(psdTotal);
            }

        }

        private void GetProceedsFromOptionsTable()
        {
            bool hasOption = (calcEngine.ExercisesOptions.Count != 0);
            if ((!hasOption)) return; // If no options exit
            decimal optExTotal = 0;
            decimal optExAmount = 0;
            decimal optInExAmount = 0;
            if (hasOption)
            {
                ProceedsFromOptions = new List<ProceedSecurities>();
                foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesOptions)
                {
                    Exercise o = v.Value;
                    ProceedSecurities optionProceeds = new ProceedSecurities();
                    optionProceeds.ProceedsName = o.Price.ToString() + " Options" + (o.IsAPFApplied && o.Shares > 0 ? " *" : "");
                    optionProceeds.Exercisable = o.Shares;
                    optionProceeds.ExerciseAmount = o.Amount;
                    optExTotal += o.Shares;
                    optExAmount += o.Amount;
                    if (calcEngine.Exercises[o.Price].Include)
                    {
                        optionProceeds.Exercised = o.Shares;
                        optionProceeds.ExerciseProceeds = o.Amount;
                        optInExAmount += o.Amount;
                    }
                    if (!IsAPFAppliedOnAnyExercise && o.IsAPFApplied && o.Shares > 0) IsAPFAppliedOnAnyExercise = true;
                    ProceedsFromOptions.Add(optionProceeds);
                }

                if (calcEngine.ExercisesOptions.Count > 0)
                {
                    ProceedSecurities optionProceedsTotal = new ProceedSecurities();
                    optionProceedsTotal.ProceedsName = "TOTAL PROCEEDS";
                    optionProceedsTotal.Exercisable = optExTotal;
                    optionProceedsTotal.ExerciseAmount = optExAmount;
                    optionProceedsTotal.Exercised = calcEngine.ExercisesObj.TotalSharesFromOpt;
                    optionProceedsTotal.ExerciseProceeds = optInExAmount;
                    ProceedsFromOptions.Add(optionProceedsTotal);
                }
            }
        }

        private void GetProceedsFromWarrantsTable()
        {
            bool hasWarrant = (calcEngine.ExercisesWarrants.Count != 0);
            if ((!hasWarrant)) return; // If no warrants exist
            decimal warExTotal = 0;
            decimal warExAmount = 0;
            decimal warInExAmount = 0;
            if (hasWarrant)
            {
                ProceedsFromWarrants = new List<ProceedSecurities>();
                foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesWarrants)
                {
                    Exercise o = v.Value;
                    ProceedSecurities warrantsProceeds = new ProceedSecurities();
                    warrantsProceeds.ProceedsName = o.Price.ToString() + " Warrants";
                    warrantsProceeds.Exercisable = o.Shares;
                    warrantsProceeds.ExerciseAmount = o.Amount;
                    warExTotal += o.Shares;
                    warExAmount += o.Amount;
                    if (calcEngine.Exercises[o.Price].Include)
                    {
                        warrantsProceeds.Exercised = o.Shares;
                        warrantsProceeds.ExerciseProceeds = o.Amount;
                        warInExAmount += o.Amount;
                    }
                    ProceedsFromWarrants.Add(warrantsProceeds);
                }

                if (calcEngine.ExercisesWarrants.Count > 0)
                {
                    ProceedSecurities warrantProceedsTotal = new ProceedSecurities();
                    warrantProceedsTotal.ProceedsName = "TOTAL PROCEEDS";
                    warrantProceedsTotal.Exercisable = warExTotal;
                    warrantProceedsTotal.ExerciseAmount = warExAmount;
                    warrantProceedsTotal.Exercised = calcEngine.ExercisesObj.TotalSharesFromWar;
                    warrantProceedsTotal.ExerciseProceeds = warInExAmount;
                    ProceedsFromWarrants.Add(warrantProceedsTotal);
                }
            }
        }

        private void GetProceedsFromPreferredWarrantsTable(bool fromLiquidation)
        {
            bool hasWarrantPref = (calcEngine.ExercisesObj.WarrantPrefAggList.Count != 0);
            if ((!hasWarrantPref)) return; // If no preferred warrants exist
            decimal warExPrefTotal = 0;
            decimal warExPrefAmount = 0;
            decimal warInExPrefAmount = 0;
            decimal warInExPrefShares = 0;

            if (hasWarrantPref)
            {
                ProceedsFromPreferredWarrants = new List<ProceedSecurities>();
                foreach (KeyValuePair<string, Exercise> v in calcEngine.ExercisesObj.WarrantPrefAggList)
                {
                    Exercise o = v.Value;
                    ProceedSecurities warPrefProceeds = new ProceedSecurities();
                    warPrefProceeds.ProceedsName = o.Price.ToString() + " " + o.ConvertsSeriesName;
                    warPrefProceeds.Exercisable = o.Shares;
                    warPrefProceeds.ExerciseAmount = o.Amount;
                    warExPrefTotal += o.Shares;
                    warExPrefAmount += o.Amount;

                    bool include = false;
                    if (fromLiquidation)
                    {
                        string key = v.Value.ConvertsInto.ToString() + "|" + v.Value.Price.ToString();
                        key = calcEngine.ExercisesObj.BuildConvertsKey(v.Value);
                        Outcome ot = calcEngine.OutcomesObj.WarrantOutcomeList[key];
                        include = ot.IncludeInLiq;
                    }
                    else
                        include = v.Value.Include;


                    if (include)
                    {
                        warPrefProceeds.Exercised = o.Shares;
                        warPrefProceeds.ExerciseProceeds = o.Amount;
                        warInExPrefAmount += o.Amount;
                        warInExPrefShares += o.Shares;
                    }
                    ProceedsFromPreferredWarrants.Add(warPrefProceeds);
                }

                if (calcEngine.ExercisesObj.WarrantPrefAggList.Count > 0)
                {
                    ProceedSecurities warPrefProceedsTotal = new ProceedSecurities();
                    warPrefProceedsTotal.ProceedsName = "TOTAL PROCEEDS";
                    warPrefProceedsTotal.Exercisable = warExPrefTotal;
                    warPrefProceedsTotal.ExerciseAmount = warExPrefAmount;
                    warPrefProceedsTotal.Exercised = warInExPrefShares;
                    warPrefProceedsTotal.ExerciseProceeds = warInExPrefAmount;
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


            if (hasSAR)
            {
                ProceedsFromSAR = new List<ProceedSAR>();
                foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesSARS)
                {
                    Exercise o = v.Value;
                    ProceedSAR sarProceeds = new ProceedSAR();
                    sarProceeds.ProceedsName = o.Price.ToString() + " Rights";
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

        private void GetProceedsFromDebtTable(bool isPreference, bool fromLiquidation)
        {
            bool hasCon = (calcEngine.ExercisesDebt.Count != 0);
            bool hasDebtPref = (calcEngine.ExercisesObj.DebtPrefAggList.Count != 0);

            // If no options, warrants exit
            if ((!hasCon) && (!hasDebtPref))
                return;

            if ((hasDebtPref && isPreference) || (hasCon && !isPreference))
            {
                decimal conProceed = 0;
                decimal conConvert = 0;
                decimal outTotal = 0;
                decimal totalPay = 0;
                decimal conPrefShares = 0;
                decimal conCommonShares = 0;
                decimal conPrefProceedIn = 0;
                string key;
                if (isPreference)
                {
                    foreach (KeyValuePair<string, Exercise> v in calcEngine.ExercisesObj.DebtPrefAggList)
                    {
                        Outcome ot = null;
                        Exercise o = v.Value;
                        bool include;
                        key = calcEngine.ExercisesObj.BuildConvertsKey(o);

                        if (calcEngine.OutcomesObj.ConOutcomeList.ContainsKey(key))
                            ot = calcEngine.OutcomesObj.ConOutcomeList[key];
                        else
                            break;

                        ProceedConvertibleDebt debt = new ProceedConvertibleDebt();
                        debt.ProceedsName = o.Price + " " + o.ConvertsSeriesName;
                        decimal outstanding = calcEngine.AdjustmentsObj.DebtAggPref[(decimal)ot.FromPrice].OustandingDebtValue;
                        debt.OutstandingConvDebt = outstanding;
                        outTotal += outstanding;

                        debt.DebtAvailabletoConvert = o.ConAvailableToConvert;
                        conConvert += o.ConAvailableToConvert;

                        if (fromLiquidation)
                        {
                            debt.AsIfConverted = ot.PoTotal;
                            conProceed += ot.PoTotal;
                        }
                        else
                        {
                            debt.AsIfConverted = ot.OptTotal;
                            conProceed += ot.OptTotal;
                        }
                        if (fromLiquidation)
                        {
                            include = ot.IncludeInLiq;
                        }
                        else
                            include = o.Include;

                        if (include)
                        {
                            debt.SharesToConvert = o.ConShares;
                            conPrefShares += o.ConShares;

                            if (fromLiquidation)
                            {
                                debt.ConversionProceeds = ot.PoTotal;
                                conPrefProceedIn += ot.PoTotal;
                            }
                            else
                            {
                                debt.ConversionProceeds = ot.OptTotal;
                                conPrefProceedIn += ot.OptTotal;
                            }

                            debt.RemainingDebt = o.TotalConDebtToPay;
                            totalPay += o.TotalConDebtToPay;
                        }
                        else
                        {
                            debt.RemainingDebt = o.TotalConDebtToPay;
                            totalPay += o.TotalConDebtToPay;
                        }
                        ProceedsFromDebt.Add(debt);
                    }

                    if (calcEngine.ExercisesObj.DebtPrefAggList.Count > 0)
                    {
                        ProceedConvertibleDebt debtTotal = new ProceedConvertibleDebt();
                        debtTotal.ProceedsName = "TOTAL PAYOUTS";
                        debtTotal.OutstandingConvDebt = outTotal;
                        debtTotal.DebtAvailabletoConvert = conConvert;
                        debtTotal.AsIfConverted = conProceed;
                        debtTotal.SharesToConvert = conPrefShares;
                        debtTotal.ConversionProceeds = conPrefProceedIn;
                        debtTotal.RemainingDebt = totalPay;
                        ProceedsFromDebt.Add(debtTotal);
                        TotalConvDebtToPay += totalPay;
                    }
                }
                else
                {
                    foreach (KeyValuePair<decimal, Exercise> v in calcEngine.ExercisesDebt)
                    {
                        Exercise o = v.Value;
                        bool include;

                        ProceedConvertibleDebt debt = new ProceedConvertibleDebt();
                        debt.ProceedsName = o.Price + " Price";
                        decimal outstanding = calcEngine.AdjustmentsObj.DebtAgg[o.Price].OustandingDebtValue;
                        debt.OutstandingConvDebt = outstanding;
                        outTotal += outstanding;

                        debt.DebtAvailabletoConvert = o.ConAvailableToConvert;
                        conConvert += o.ConAvailableToConvert;

                        debt.AsIfConverted = calcEngine.Exercises[o.Price].ConProceeds;
                        conProceed += calcEngine.Exercises[o.Price].ConProceeds;

                        include = calcEngine.Exercises[o.Price].Include;

                        if (include)
                        {
                            debt.SharesToConvert = o.ConShares;
                            conCommonShares += o.ConShares;

                            debt.ConversionProceeds = calcEngine.Exercises[o.Price].ConProceeds;
                            conPrefProceedIn += calcEngine.Exercises[o.Price].ConProceeds;
                            conSharesIn += calcEngine.Exercises[o.Price].ConShares;

                            debt.RemainingDebt = o.TotalConDebtToPay;
                            totalPay += o.TotalConDebtToPay;
                        }
                        else
                        {
                            debt.RemainingDebt = o.TotalConDebtToPay;
                            totalPay += o.TotalConDebtToPay;
                        }
                        ProceedsFromDebt.Add(debt);
                    }

                    if (calcEngine.ExercisesDebt.Count > 0)
                    {
                        ProceedConvertibleDebt debtTotal = new ProceedConvertibleDebt();
                        debtTotal.ProceedsName = "TOTAL PAYOUTS";
                        debtTotal.OutstandingConvDebt = outTotal;
                        debtTotal.DebtAvailabletoConvert = conConvert;
                        debtTotal.AsIfConverted = conProceed;
                        debtTotal.SharesToConvert = conCommonShares;
                        debtTotal.ConversionProceeds = conPrefProceedIn;
                        debtTotal.RemainingDebt = totalPay;
                        ProceedsFromDebt.Add(debtTotal);
                        TotalConvDebtToPay += totalPay;
                    }
                }
            }
        }

        private void GetCSATotalCommonAfterConversionsTable()
        {
            decimal totShares = 0;
            decimal totAmount = 0;
            CSATotalCommonAfterConversions = new List<TotalCommonAfterConversion>();
            TotalCommonAfterConversion totalCommon = new TotalCommonAfterConversion();
            totalCommon.Description = "Common Shares (Before any conversions)";
            totalCommon.Shares = calcEngine.CommonShares;
            totalCommon.Amount = calcEngine.PricePerCommonShare * calcEngine.CommonShares;
            totShares += calcEngine.CommonShares;
            totAmount += calcEngine.PricePerCommonShare * calcEngine.CommonShares;

            CSATotalCommonAfterConversions.Add(totalCommon);

            if (calcEngine.OutcomesObj.HasStockDiv)
            {
                TotalCommonAfterConversion totalStockDiv = new TotalCommonAfterConversion();
                totalStockDiv.Description = "Paid-in-Kind Dividends (Common Shares):";
                totalStockDiv.Shares = calcEngine.OutcomesObj.TotalStockDivPIK;
                totalStockDiv.Amount = calcEngine.PricePerCommonShare * calcEngine.OutcomesObj.TotalStockDivPIK;
                totShares += calcEngine.OutcomesObj.TotalStockDivPIK;
                totAmount += calcEngine.PricePerCommonShare * calcEngine.OutcomesObj.TotalStockDivPIK;
                CSATotalCommonAfterConversions.Add(totalStockDiv);
            }

            if (calcEngine.OutcomesObj.HasRestricted)
            {
                TotalCommonAfterConversion totalRestricted = new TotalCommonAfterConversion();
                totalRestricted.Description = "Restricted Common";
                totalRestricted.Shares = calcEngine.RestrictedCommon;
                totalRestricted.Amount = calcEngine.PricePerCommonShare * calcEngine.RestrictedCommon;
                totShares += calcEngine.RestrictedCommon;
                totAmount += calcEngine.PricePerCommonShare * calcEngine.RestrictedCommon;
                CSATotalCommonAfterConversions.Add(totalRestricted);
            }

            if (calcEngine.ExercisesOptions.Count != 0)
            {
                TotalCommonAfterConversion totalExercises = new TotalCommonAfterConversion();
                totalExercises.Description = "Total Options Exercised into Common";
                totalExercises.Shares = calcEngine.ExercisesObj.TotalSharesFromOpt;
                totalExercises.Amount = calcEngine.PricePerCommonShare * calcEngine.ExercisesObj.TotalSharesFromOpt;
                totShares += calcEngine.ExercisesObj.TotalSharesFromOpt;
                totAmount += calcEngine.PricePerCommonShare * calcEngine.ExercisesObj.TotalSharesFromOpt;
                CSATotalCommonAfterConversions.Add(totalExercises);
            }

            if (calcEngine.ExercisesWarrants.Count != 0)
            {
                TotalCommonAfterConversion totalWarrants = new TotalCommonAfterConversion();
                totalWarrants.Description = "Total Warrants Exercised into Common";
                totalWarrants.Shares = calcEngine.ExercisesObj.TotalSharesFromWar;
                totalWarrants.Amount = calcEngine.PricePerCommonShare * calcEngine.ExercisesObj.TotalSharesFromWar;
                totShares += calcEngine.ExercisesObj.TotalSharesFromWar;
                totAmount += calcEngine.PricePerCommonShare * calcEngine.ExercisesObj.TotalSharesFromWar;
                CSATotalCommonAfterConversions.Add(totalWarrants);
            }

            if (calcEngine.ExercisesDebt.Count != 0)
            {
                TotalCommonAfterConversion totalDebt = new TotalCommonAfterConversion();
                totalDebt.Description = "Proceeds from Converted Debt";
                totalDebt.Shares = conSharesIn;
                totalDebt.Amount = calcEngine.PricePerCommonShare * conSharesIn;
                totShares += conSharesIn;
                totAmount += calcEngine.PricePerCommonShare * conSharesIn;
                CSATotalCommonAfterConversions.Add(totalDebt);
            }

            if (calcEngine.OutcomesObj.PrefCount != 0)
            {
                TotalCommonAfterConversion totalPreferred = new TotalCommonAfterConversion();
                totalPreferred.Description = "Total Preferred Converted into Common";
                totalPreferred.Shares = calcEngine.TotalPreferredConvertedToCommon;
                totalPreferred.Amount = calcEngine.PricePerCommonShare * calcEngine.TotalPreferredConvertedToCommon;
                totShares += calcEngine.TotalPreferredConvertedToCommon;
                totAmount += calcEngine.PricePerCommonShare * calcEngine.TotalPreferredConvertedToCommon;
                CSATotalCommonAfterConversions.Add(totalPreferred);
            }

            //Total line
            TotalCommonAfterConversion total = new TotalCommonAfterConversion();
            total.Description = "TOTAL COMMON AFTER ALL CONVERSIONS";
            total.Shares = totShares;
            total.Amount = totAmount;
            CSATotalCommonAfterConversions.Add(total);
        }

        private void GetCSATotalAmountAvailableTable()
        {
            CSATotalAmountAvailableToCommon = new List<TotalAmountAvailableToCommon>();
            TotalAmountAvailableToCommon totalDistEquity = new TotalAmountAvailableToCommon();
            totalDistEquity.Description = "Total Distributable Equity ";
            totalDistEquity.Amount = calcEngine.DistE;
            CSATotalAmountAvailableToCommon.Add(totalDistEquity);

            if (calcEngine.OutcomesObj.PrefCount != 0)
            {
                TotalAmountAvailableToCommon LessTotal = new TotalAmountAvailableToCommon();
                if (calcEngine.OutcomesObj.HasCap)
                    LessTotal.Description = "Less Total Dividends,  Preference  and Participation Cap Payouts";
                else
                    LessTotal.Description = "Less Total Dividend and Preference Payouts";

                LessTotal.Amount = calcEngine.OutcomesObj.TotalDividendPreferencePayout * -1;
                CSATotalAmountAvailableToCommon.Add(LessTotal);
            }

            bool hasSAR = (calcEngine.ExercisesSARS.Count != 0);
            if (hasSAR)
            {
                TotalAmountAvailableToCommon LessSAR = new TotalAmountAvailableToCommon();
                LessSAR.Description = "Less Stock Appreciation Rights Payouts";
                LessSAR.Amount = sarPay * -1;
                CSATotalAmountAvailableToCommon.Add(LessSAR);
            }

            //Total Line
            TotalAmountAvailableToCommon Total = new TotalAmountAvailableToCommon();
            Total.Description = "TOTAL AVAILABLE TO COMMON";
            Total.Amount = (calcEngine.DistE) - calcEngine.OutcomesObj.TotalDividendPreferencePayout - sarPay;
            CSATotalAmountAvailableToCommon.Add(Total);
        }
    }
}