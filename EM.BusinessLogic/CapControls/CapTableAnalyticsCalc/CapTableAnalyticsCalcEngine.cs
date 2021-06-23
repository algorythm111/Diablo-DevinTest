using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Common.AnalyticsCalc;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace EM.BusinessLogic.Analytics.CapTableAnalyticsCalc
{
    public class CapTableAnalyticsCalcEngine
    {
        #region Private Variables
        private Outcomes outcomes;
        private Adjustments adjustments;
        private decimal TotalDebtAdjust;
        private int capTableVersionId = 0;
        #endregion
        public int CompanyId { get; set; }
        public int ScenarioID { get; set; }
        public OutcomeScenarioForReports Scenario { get; set; }
        public decimal EnterpriseValue { get; set; }
        public decimal? OVEnterpriseValue { get; set; }
        public DateTime ExitDate { get; set; } //TODO:  was CloseDate in WICalc
        public CapControls.Common.Exercises ExercisesObj { get; set; }
        public Dictionary<string, Outcome> Outcomes { get { return outcomes.SeriesChoiceList; } }
        public Dictionary<decimal, Exercise> Exercises { get { return ExercisesObj.ExerciseList; } }
        public Dictionary<decimal, Exercise> ExercisesOptions { get { return ExercisesObj.OptionAggListWorking; } }
        public Dictionary<string, Exercise> ExercisesOptionsFull { get { return ExercisesObj.OptionAggListFull; } }
        public Dictionary<decimal, Exercise> ExercisesWarrants { get { return ExercisesObj.WarrantAggListWorking; } }
        public Dictionary<decimal, Exercise> ExercisesSARS { get { return ExercisesObj.SARSAggListWorking; } }
        public Dictionary<decimal, Exercise> ExercisesDebt { get { return ExercisesObj.DebtAggListWorking; } }
        public List<Adjustment> Adjustments { get { return adjustments.AdjustmentList; } }
        public int TotalPositiveAdj { get { return adjustments.TotalPositive; } }
        public int TotalNegativeAdj { get { return adjustments.TotalNegative; } }
        public decimal TAEV { get { return adjustments.TotalAdjustedEnterpriseValue; } }
        public bool Liquidation { get; set; }
        public Adjustments AdjustmentsObj { get { return adjustments; } }
        public decimal DistE
        {
            get
            {
                decimal de = 0;
                de = adjustments.TotalAdjustedEnterpriseValue;

                if (Liquidation)
                {
                    de += ExercisesObj.TotalProceedsFromWarPrefInclude;
                }
                else
                {
                    de += ExercisesObj.TotalProceedsFromOptInclude;
                    de += ExercisesObj.TotalProceedsFromWarInclude;
                    de += ExercisesObj.TotalProceedsFromWarPrefInclude;
                }

                if (de < 0)
                    de = 0;
                return de;
            }
        }
        public decimal DistD
        {
            get
            {
                decimal de = 0;
                de = DistE;
                if (AdjustmentsObj.TotalNonConDebtBySeries > 0)
                    de += AdjustmentsObj.GetNonConDebtAmount();

                if (AdjustmentsObj.TotalConDebtBySeries > 0)
                    de += ExercisesObj.TotalConDebtToPay;

                //if (Scenario.CarveOuts.Count > 0)
                //{
                //    foreach (OutcomeScenarioCarveOut ocs in Scenario.CarveOuts)
                //    {
                //        de += (Liquidation) ? ocs.AllocationAmount : ocs.TotalAdjustment;
                //    }                    
                //}

                return de;
            }
        }
        public decimal PricePerCommonShare { get; set; }
        public decimal TotalCommonAfterConversions { get; set; }
        private decimal totalAvailableToCommon;
        public decimal CommonShares { get; set; }
        public decimal RestrictedCommon { get; set; }
        public decimal TotalPreferredConvertedToCommon { get; set; }
        public string ScenarioName { get; set; }
        public bool forEV { get; set; }
        public bool LiquidationCommon { get; set; }
        public Dictionary<int, decimal> GrpTotal { get; set; }
        public Dictionary<int, decimal> GrpPayout { get; set; }
        public Dictionary<string, Guid> SeriesGuids = new Dictionary<string, Guid>();
        public Outcomes OutcomesObj { get { return outcomes; } }
        public AllClientData ClientData { get; set; }

        public CapTableAnalyticsCalcEngine(int companyId, int scenarioID, ICapControlsRepository capControlsRep)
        {
            CompanyId = companyId;
            ScenarioID = scenarioID;
            ClientData = new AllClientData(companyId, capControlsRep);
        }

        public CapTableAnalyticsCalcEngine(int companyId, int scenarioID) //TODO:  adding this to reduce build errors for WFA report
        {
            CompanyId = companyId;
            ScenarioID = scenarioID;
            ClientData = new AllClientData(CompanyId, 0); 
        }

        public void SetupCalc(int curScenarioID, AllClientData clientData = null)
        {
            ClientData = clientData;
            // Load new scenario
            if ((ScenarioID != curScenarioID) || (Scenario == null))
            {

                Scenario = new OutcomeScenarioForReports(CompanyId, curScenarioID, false, clientData);
                ScenarioName = Scenario.Description;
            }

            if (OVEnterpriseValue == null)
                EnterpriseValue = Scenario.EnterpriseValue;
            else
                EnterpriseValue = (decimal)OVEnterpriseValue;

            //EnterpriseValue = Scenario.EnterpriseValue;

            DataTable outDT = null;
            DataTable exDT = null;
            DataTable debtDT = null;
            DataTable warDT = null;
            DataTable conDT = null;
            DataTable adjDT = null;
            DataTable debtDetDT = null;

            if ((ExercisesObj == null) || (outcomes == null) || (adjustments == null) || ExitDate != Scenario.CloseDate)
            {
                DataSet ds = new CapControls.AnalyticsCalculation.CalcProcedures(CompanyId, clientData, capTableVersionId).spGetAnalyticsAll(Scenario.CloseDate, (int)Scenario.ScenarioID);

                // Get exerciseable from results
                outDT = ds.Tables[0];
                warDT = ds.Tables[1];
                exDT = ds.Tables[2];
                debtDT = ds.Tables[3];
                conDT = ds.Tables[4];
                adjDT = ds.Tables[5];
                debtDetDT = ds.Tables[6];
            }
            // Load client data
            if ((adjustments == null) || (ScenarioID != curScenarioID) || (ExitDate != Scenario.CloseDate))
                adjustments = new Adjustments(CompanyId, EnterpriseValue, curScenarioID, (DateTime)Scenario.CloseDate, true, 0, adjDT, debtDetDT, capTableVersionId, clientData);
            if ((ExercisesObj == null) || (ExitDate != Scenario.CloseDate))
                ExercisesObj = new CapControls.Common.Exercises(CompanyId, (DateTime)Scenario.CloseDate, adjustments, exDT, debtDT);
            if ((outcomes == null) || (ExitDate != Scenario.CloseDate))
                outcomes = new Outcomes(CompanyId, (DateTime)Scenario.CloseDate, ExercisesObj.DeltaList, ExercisesObj, outDT, warDT, conDT, capTableVersionId, clientData);

            ScenarioID = curScenarioID;
            ExitDate = (DateTime)Scenario.CloseDate;
        }

        public void RunCalc(int curScenarioID, Adjustments curAdjustments, CapControls.Common.Exercises curExercises, Outcomes curOutcomes, OutcomeScenarioForReports scenario, AllClientData clientData = null)
        {
            if (ClientData == null && clientData != null)
                ClientData = clientData;
            // Save scenario
            Scenario = scenario;

            // Save adjustments
            adjustments = curAdjustments;

            // Save outcomes
            outcomes = curOutcomes;

            // Save exercises
            ExercisesObj = curExercises;

            RunCalc(curScenarioID, ClientData);
        }

        public void RunCalc(int curScenarioID, AllClientData clientData = null)
        {
            SetupCalc(curScenarioID, clientData);

            // Run calc
            InnerIteration();

            // Adjust TAEV after final price for convertible debt
            //            if (!Liquidation)
            adjustments.TotalAdjustedEnterpriseValue += ExercisesObj.TotalConDebtConverted;

            // Setup aggregations
            bool aggSeries = false;

            if (forEV)
                aggSeries = true;
            if (Liquidation)
                aggSeries = true;

            // aggregate by decision
            OutcomesObj.AggregateByDecision(aggSeries, SeriesGuids);

            // Reset liq descriptions
            if (Liquidation)
            {
                //	Try to leverage existing client data              
                if (clientData == null)
                    clientData = ClientData ?? outcomes.ClientData ?? Scenario.ClientData ?? new AllClientData(CompanyId, capTableVersionId);
                if (ClientData == null && clientData != null)
                    ClientData = clientData;

                if (clientData != null && clientData.LoadTime.Seconds == 0)
                {
                    clientData = new AllClientData(CompanyId, clientData.capControlsRepository);
                }
                if (ClientData.LoadTime.Seconds == 0 && clientData.LoadTime.Seconds != 0)
                    ClientData = clientData;

                //	Make sure we have the tables we need
                clientData.PullData(TableNames.v_cc_ClientOutcomeScenarioSeniorityWithProposed, TableNames.v_cc_preferred, TableNames.v_cc_security_series_with_proposed);

                //	Get seniority from Outcome Senario
                var ocPreferred = clientData.v_cc_ClientOutcomeScenarioSeniorityWithProposedData.Where(p => p.ScenarioID == ScenarioID)
                    .Select(p => new { p.SecuritySeriesID, p.Seniority }).ToList();
                var seniority = ocPreferred
                    //	Add in preferred series that are not in the outcome scenario
                    .Concat(clientData.v_cc_preferredData
                        .Where(p => !ocPreferred.Any(o => o.SecuritySeriesID == p.SecuritySeriesID))
                        .Select(p => new { p.SecuritySeriesID, p.Seniority }))
                    //	Create Seniority items and renumber
                    .Join(clientData.v_cc_security_series_with_proposedData, p => p.SecuritySeriesID, s => s.SecuritySeriesID,
                        (p, s) => new Seniority(CompanyId, s.SecuritySeriesID, s.Name, p.Seniority, false, false))
                        .OrderBy(p => p.SecuritySeriesID)
                        .Renumber()
                        .ToList();

                //	Update seniority ID
                Outcomes.Values.Join(seniority, o => o.SeriesID, s => s.SecuritySeriesID, (o, s) => new { o, s }).ToList()
                    .ForEach(j =>
                    {
                        j.o.Seniority = j.s.SeniorityLevel;
                        j.o.SeniorityDesc = j.s.SeniorityDescription;
                    });
            }
        }

        private void InnerIteration()
        {
            adjustments.EnterpriseValue = EnterpriseValue;

            // Get starting price per share
            PricePerCommonShare = GetStartPricePerShare();

            Liquidation = false;

            if (InLiquidation())
            {
                //Not enough money
                Liquidation = true;
                if (!RunLiquidation())
                {
                    Liquidation = false;
                    ExercisesObj.ResetIncludeList();
                    OutcomesObj.ClearWarrantDebtPref();
                }
                else
                {
                    return;
                }
            }


            if (Scenario.AllCOStatic)
                HandleCarveout();
            else
            {
                // Clear carveout and readjust taev before
                // starting liquid calc
                adjustments.TotalCarveOut = 0;
                adjustments.RecalcTAEV();
            }

            CommonShares = outcomes.TotalCommon;
            RestrictedCommon = outcomes.TotalRestricted;

            // loop through all deltas and exercise
            ExerciseLoop();

            //Adjust convertible debt
            PricePerCommonShare = PPSCalc(PricePerCommonShare, PricePerCommonShare);

            if (OutcomesObj.AdjustBasePrefs())
            {
                // Run calc one more time after adjust base prefs
                // as some calc choices may change
                // This may not be needed anymore since the second pass has 
                // been added below.  
                PricePerCommonShare = PPSCalc(PricePerCommonShare, PricePerCommonShare);
            }

            ExercisesObj.ResetIncludeList();
            OutcomesObj.ClearWarrantDebtPref();

            // Run one more time to exclude any exercises that have fallen out
            // loop through all deltas and exercise
            ExerciseLoop();

            PricePerCommonShare = PPSCalc(PricePerCommonShare, PricePerCommonShare);

            OutcomesObj.AdjustCommonShares();
            ExercisesObj.CalculateExerciseTotals(PricePerCommonShare);
        }

        private void HandleCarveout()
        {
            // Temporary
            decimal total = 0;

            foreach (OutcomeScenarioCarveOut oc in Scenario.CarveOuts)
                total += oc.GetAdjustmentAmount(EnterpriseValue, DistE, outcomes.SeriesList);

            adjustments.TotalCarveOut = total;
            adjustments.RecalcTAEV();
        }

        private decimal GetStartPricePerShare()
        {
            CalulateOutcomeTotals(0);
            CommonShares = outcomes.TotalCommon;
            RestrictedCommon = outcomes.TotalRestricted;

            decimal spps = 0;

            if ((outcomes.TotalCCPShares + CommonShares + RestrictedCommon) > 0)
                spps = (adjustments.TotalAdjustedEnterpriseValue - (outcomes.TotalCCPDividend + outcomes.TotalCCPBasePreference)) / (outcomes.TotalCCPShares + CommonShares + RestrictedCommon);

            return PPSCalc(spps, spps);
        }

        private void CalulateOutcomeTotals(decimal curPricePerCommonShare)
        {
            outcomes.CalulateOutcomeTotals(curPricePerCommonShare);
            ExercisesObj.CalculateExerciseTotals(curPricePerCommonShare);

            TotalPreferredConvertedToCommon = outcomes.TotalOptCommonShares;
            TotalCommonAfterConversions = CommonShares + RestrictedCommon + ExercisesObj.TotalOptWarExercisedIntoCommon + TotalPreferredConvertedToCommon + ExercisesObj.TotalConDebtIntoCommon + OutcomesObj.TotalStockDivPIK;
            totalAvailableToCommon = (adjustments.TotalAdjustedEnterpriseValue) + ExercisesObj.TotalProceedsFromOptWar - outcomes.TotalDividendPreferencePayout - ExercisesObj.TotalProceedsFromSAR + ExercisesObj.TotalConDebtConverted;
            //			totalAvailableToCommon = (adjustments.TotalAdjustedEnterpriseValue) + ExercisesObj.TotalProceedsFromOptWar - outcomes.TotalDividendPreferencePayout + ExercisesObj.TotalConDebtConverted;
        }

        private bool InLiquidation()
        {
            bool liquidation = false;

            // Reset carveout
            adjustments.TotalCarveOut = 0;
            adjustments.RecalcTAEV();

            if (outcomes.CalulateOutcomeTotals(0))
                LiquidationCommon = true;

            decimal newTotalPayout = outcomes.TotalPayoutAmount;
            decimal newTAEV = TAEV;

            // Check for warrants to prefered
            if ((ExercisesObj.WarrantPrefAggList.Count > 0) || (ExercisesObj.DebtPrefAggList.Count > 0))
            {
                foreach (KeyValuePair<string, Outcome> ov in OutcomesObj.WarrantOutcomeList)
                {
                    Outcome o = ov.Value;
                    o.PriceCommonShare = 0;
                    o.CalculateTotals(true);

                    if (o.Delta < 0)
                    {
                        // Add redemp/lp to payout
                        if (o.RedemptionTotal > o.LpTotal)
                        {
                            if (o.CcpTotal > o.RedemptionTotal)
                            {
                                LiquidationCommon = true;
                                newTotalPayout += o.CcpTotal;
                            }
                            else
                                newTotalPayout += o.RedemptionTotal;
                        }
                        else
                        {
                            if (o.CcpTotal > o.LpTotal)
                            {
                                LiquidationCommon = true;
                                newTotalPayout += o.CcpTotal;
                            }
                            else
                                newTotalPayout += o.LpTotal;
                        }

                        // Add proceeds to TAEV
                        string key = OutcomesObj.BuildConvertsKey(o);
                        newTAEV += ExercisesObj.WarrantPrefAggList[key].Amount;
                    }
                }

                foreach (KeyValuePair<string, Outcome> ov in OutcomesObj.ConOutcomeList)
                {
                    Outcome o = ov.Value;
                    o.PriceCommonShare = 0;
                    o.CalculateTotals(true);

                    if (o.Delta < 0)
                    {
                        // Add redemp/lp to payout
                        if (o.RedemptionTotal > o.LpTotal)
                        {
                            if (o.CcpTotal > o.RedemptionTotal)
                            {
                                LiquidationCommon = true;
                                newTotalPayout += o.CcpTotal;
                            }
                            else
                                newTotalPayout += o.RedemptionTotal;
                        }
                        else
                        {
                            if (o.CcpTotal > o.LpTotal)
                            {
                                LiquidationCommon = true;
                                newTotalPayout += o.CcpTotal;
                            }
                            else
                                newTotalPayout += o.LpTotal;
                        }

                        string key = OutcomesObj.BuildConvertsKey(o);
                        newTAEV += ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                    }
                }
            }

            HandleCarveout();

            // Check that total payout is greater than taev
            if (newTotalPayout >= newTAEV - adjustments.TotalCarveOut)
            {
                liquidation = true;
            }

            return liquidation;
        }

        private bool RunLiquidation()
        {
            // Reset carveout
            adjustments.TotalCarveOut = 0;
            adjustments.RecalcTAEV();

            // Add outstanding debt back in as it will be adjusted through liquidation.
            decimal curTAEV = TAEV;// +adjustments.DebtVal;
            decimal sengrpLPTotal = 0;

            // Handle carveout
            if (Scenario.AllCOStatic)
                curTAEV = HandleLiquidationCarveout(curTAEV);

            // Create grp totals
            GrpTotal = new Dictionary<int, decimal>();
            GrpPayout = new Dictionary<int, decimal>();
            // Check seniority
            int lastSen = 0;

            if (outcomes.SeriesOutcomeList.Count > 0)
                lastSen = outcomes.SeriesOutcomeList.ElementAt(0).Value.Seniority;

            outcomes.MaxSeniority = (short)new[]
            {
                outcomes.MaxSeniority,
                OutcomesObj.WarrantOutcomeList.Any() ? OutcomesObj.WarrantOutcomeList.Values.Max(v => v.Seniority) : 0,
                OutcomesObj.ConOutcomeList.Any() ? OutcomesObj.ConOutcomeList.Values.Max(v => v.Seniority) : 0
            }.Max();

            // Loop through each seniority
            bool firstPass = true;
            decimal poTotal = 0;
            int loop = 0;
            decimal curCarveout = adjustments.TotalCarveOut;

            while (loop < 10)
            {
                curTAEV = TAEV;
                poTotal = 0;
                firstPass = true;
                ExercisesObj.ResetIncludeList();
                OutcomesObj.ClearWarrantDebtPref();

                for (int i = 1; i < outcomes.MaxSeniority + 1; i++)
                {
                    sengrpLPTotal = 0;

                    List<Outcome> grpOutcomes = new List<Outcome>();
                    SortedList<decimal, Outcome> warList = new SortedList<decimal, Outcome>();
                    SortedList<decimal, Outcome> debtList = new SortedList<decimal, Outcome>();

                    // Get current seniority group total with warrants/debt
                    // subtract any debts that do not convert from TAEV
                    // because debt values that do not convert must be paid first.
                    decimal curDebtAdjust = 0;
                    decimal curWarAdjust = 0;
                    sengrpLPTotal = GetGrpTotals(firstPass, grpOutcomes, warList, i, debtList, out curDebtAdjust, out curWarAdjust);

                    // Add debt adjust for all convertible debt that is converting
                    curTAEV += curDebtAdjust;

                    // Add warrant adjust
                    curTAEV += curWarAdjust;

                    // Are we fully funded
                    if ((curTAEV >= sengrpLPTotal) && (curTAEV > 0))
                    {
                        // Adjust TAEV
                        curTAEV -= HandleFullyFunded(grpOutcomes, warList, debtList);
                    }
                    // Are we partially funded
                    else if (curTAEV > 0)
                    {
                        // This handler returns new taev not subtraction
                        // Add convertible debt subtraction back into curTAEV
                        //                    if (!firstPass)
                        //                    {
                        curTAEV -= curDebtAdjust;
                        curTAEV -= curWarAdjust;
                        //                    }

                        if (curTAEV <= 0)
                            HandleNoFunding(grpOutcomes, warList, debtList);
                        else
                            curTAEV = HandlePartiallyFunded(grpOutcomes, warList, curTAEV, debtList, firstPass, i);
                    }
                    // No funding
                    else
                    {
                        HandleNoFunding(grpOutcomes, warList, debtList);
                    }

                    if (firstPass)
                        firstPass = false;
                }

                // Add to outcomes list in delta order
                int maxKey = 0;
                foreach (KeyValuePair<string, Outcome> v in outcomes.SeriesOutcomeList)
                {
                    int secKey = OutcomesObj.ParseKeySecID(v.Key);
                    if (maxKey < secKey)
                        maxKey = secKey;
                }

                // Calc total proceeds from warrants
                ExercisesObj.TotalProceedsFromWarPrefInclude = 0;
                TotalDebtAdjust = 0;

                foreach (KeyValuePair<decimal, decimal> v in ExercisesObj.DeltaList)
                {
                    // Find any Warrants into preferred that contain delta and include
                    foreach (KeyValuePair<string, Outcome> kv in OutcomesObj.WarrantOutcomeList)
                    {
                        // Found the outcome so add it if not already added
                        if (kv.Value.Delta == v.Value)
                        {
                            if (kv.Value.IncludeInLiq)
                            {
                                maxKey++;
                                string key = OutcomesObj.BuildNewSeriesKey(kv.Value.SeriesID, "W" + kv.Value.FromPrice.ToString());

                                outcomes.SeriesOutcomeList.Add(key, kv.Value);
                                ExercisesObj.TotalProceedsFromWarPrefInclude += ExercisesObj.WarrantPrefAggList[kv.Key].Amount;
                                ExercisesObj.WarrantPrefAggList[kv.Key].Include = true;
                            }
                        }
                    }

                    // Find any debtsinto preferred that contain delta and include
                    foreach (KeyValuePair<string, Outcome> kv in OutcomesObj.ConOutcomeList)
                    {
                        // Found the outcome so add it if not already added
                        if (kv.Value.Delta == v.Value)
                        {
                            if (kv.Value.IncludeInLiq)
                            {
                                maxKey++;
                                string key = OutcomesObj.BuildNewSeriesKey(kv.Value.SeriesID, "C" + kv.Value.FromPrice.ToString());

                                outcomes.SeriesOutcomeList.Add(key, kv.Value);

                                key = OutcomesObj.BuildConvertsKey(kv.Value);
                                ExercisesObj.DebtPrefAggList[key].Include = true;
                                ExercisesObj.CalculateExerciseTotals(0);
                                TotalDebtAdjust += ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                            }
                        }
                    }
                }

                foreach (KeyValuePair<string, Outcome> v in outcomes.SeriesOutcomeList)
                {
                    poTotal += v.Value.PoTotal;
                }
                loop++;

                if (!Scenario.AllCOStatic)
                {
                    // Clear carveout between loops
                    adjustments.TotalCarveOut = 0;
                    adjustments.RecalcTAEV();

                    HandleLiquidationCarveout(TAEV);

                    if (curCarveout == adjustments.TotalCarveOut)
                    {
                        break;
                    }
                    else
                    {
                        GrpPayout = new Dictionary<int, decimal>();
                    }

                    curCarveout = adjustments.TotalCarveOut;
                }
                else
                    break;
            }
            // We need to check for unallocated which means that we 
            // have reached a liquid situation and need to rewind 
            // and run as such
            if (Math.Round((DistE - adjustments.DebtVal) + TotalDebtAdjust, 6, MidpointRounding.AwayFromZero) > Math.Round(poTotal, 6, MidpointRounding.AwayFromZero) && (!LiquidationCommon))
            {
                return false;
            }
            return true;
        }

        private void ExerciseLoop()
        {
            decimal prevPricePerCommonShare;

            // loop through all deltas and exercise
            foreach (KeyValuePair<decimal, decimal> v in ExercisesObj.DeltaList)
            {
                Exercise e = null;
                prevPricePerCommonShare = PricePerCommonShare;

                // If exercise list contains delta then include
                if (ExercisesObj.ExerciseList.ContainsKey(v.Key))
                {
                    e = ExercisesObj.ExerciseList[v.Key];
                    e.Include = true;
                }

                // Find any Warrants into preferred that contain delta and exercise
                foreach (KeyValuePair<string, Outcome> kv in OutcomesObj.WarrantOutcomeList)
                {
                    // Found the outcome so add it if not already added
                    if (kv.Value.Delta == v.Value)
                    {
                        // Check if already exists
                        bool bAdd = true;
                        int maxKey = 0;

                        foreach (KeyValuePair<string, Outcome> ovp in OutcomesObj.SeriesOutcomeList)
                        {
                            if ((ovp.Value.Delta == kv.Value.Delta) &&
                                (ovp.Value.FromID == kv.Value.FromID) &&
                                (ovp.Value.FromPrice == kv.Value.FromPrice))
                            {
                                bAdd = false;
                            }

                            int curKey = OutcomesObj.ParseKeySecID(ovp.Key);
                            if (curKey > maxKey)
                                maxKey = curKey;
                        }

                        // If not in list then add it
                        if (bAdd)
                        {
                            //                            string key = OutcomesObj.BuildNewSeriesKey((maxKey + 1));
                            //                            string key = OutcomesObj.BuildNewSeriesKey(((int)kv.Value.FromID));
                            string key = OutcomesObj.BuildNewSeriesKey((kv.Value.SeriesID), "W" + kv.Value.FromPrice.ToString());


                            OutcomesObj.SeriesOutcomeList.Add(key, kv.Value);
                            //Exercise the warrant
                            key = OutcomesObj.BuildConvertsKey(kv.Value);
                            if (ExercisesObj.WarrantPrefAggList.ContainsKey(key))
                            {
                                ExercisesObj.WarrantPrefAggList[key].Include = true;
                            }                            
                        }
                    }
                }

                // Find any debts into preferred that contain delta and exercise
                foreach (KeyValuePair<string, Outcome> kv in OutcomesObj.ConOutcomeList)
                {
                    // Found the outcome so add it if not already added
                    if (kv.Value.Delta == v.Value)
                    {
                        // Check if already exists
                        bool bAdd = true;
                        int maxKey = 0;

                        foreach (KeyValuePair<string, Outcome> ovp in OutcomesObj.SeriesOutcomeList)
                        {
                            if ((ovp.Value.Delta == kv.Value.Delta) &&
                                (ovp.Value.FromID == kv.Value.FromID) &&
                                (ovp.Value.FromPrice == kv.Value.FromPrice))
                            {
                                bAdd = false;

                            }

                            int curKey = OutcomesObj.ParseKeySecID(ovp.Key);
                            if (curKey > maxKey)
                                maxKey = curKey;
                        }

                        // If not in list then add it
                        if (bAdd)
                        {
                            string key = OutcomesObj.BuildNewSeriesKey((kv.Value.SeriesID), "C" + kv.Value.FromPrice.ToString());

                            OutcomesObj.SeriesOutcomeList.Add(key, kv.Value);
                            //Exercise the warrant
                            key = OutcomesObj.BuildConvertsKey(kv.Value);
                            if (ExercisesObj.DebtPrefAggList.ContainsKey(key))
                            {
                                ExercisesObj.DebtPrefAggList[key].Include = true;
                            }
                        }
                    }
                }

                PricePerCommonShare = PPSCalc(PricePerCommonShare, PricePerCommonShare);

                bool exSuccess = true;
                // Check if common exercise was successful
                if (e != null)
                {
                    decimal price = e.Price;
                    decimal ppcs = PricePerCommonShare;

                    //if (e.Price > PricePerCommonShare)
                    if (price >= ppcs)
                    {
                        //We are done remove from list and exit
                        e.Include = false;
                        exSuccess = false;
                    }
                }

                // Check warrants and debts for success
                List<string> remove = new List<string>();

                foreach (KeyValuePair<string, Outcome> ovp in OutcomesObj.SeriesOutcomeList)
                {
                    if ((ovp.Value.FromID != null))
                    //					if ((ovp.Value.Delta == v.Value) && (ovp.Value.FromID != null))
                    {
                        decimal fp = (decimal)ovp.Value.FromPrice;
                        decimal ppcs = PricePerCommonShare * ovp.Value.ConvFactor;
                        decimal bpp = (decimal)ovp.Value.BasePrefPrice;
                        decimal? cap = null;

                        if (ovp.Value.FixedCap != null)
                            cap = (decimal)ovp.Value.FixedCap;
                        else if (ovp.Value.PercentCap != null)
                            cap = (decimal)ovp.Value.PercentCap * ovp.Value.PricePerUnit;

                        bool notConvert = true;

                        if (ovp.Value.IsParticipating)
                        {
                            decimal tot = (((!ovp.Value.IsRedeemable) ? ppcs : 0) + bpp);
                            decimal x = tot;

                            if (cap != null)
                            {
                                if (tot < (decimal)cap)
                                    x = tot;
                                else
                                {
                                    if (ppcs > (decimal)cap)
                                        x = ppcs;
                                    else
                                        x = (decimal)cap;
                                }
                            }

                            //							notConvert = ((fp >= (((!ovp.Value.IsRedeemable) ? ppcs : 0) + bpp)) || (ppcs <= 0));
                            notConvert = ((fp >= x) || (ppcs <= 0));
                        }
                        else
                            notConvert = (((fp >= ppcs && fp >= bpp)) || (ppcs <= 0));                        

                        if (notConvert)
                        {
                            exSuccess = false;

                            // Remove from warrant and outcome
                            string key = OutcomesObj.BuildConvertsKey(ovp.Value);                            
                            if (ovp.Value.FromType == SecurityIssueTypes.Warrant && ExercisesObj.WarrantPrefAggList.ContainsKey(key))
                                ExercisesObj.WarrantPrefAggList[key].Include = false;                                
                            else if (ovp.Value.FromType == SecurityIssueTypes.ConDebt && ExercisesObj.DebtPrefAggList.ContainsKey(key))                               
                                    ExercisesObj.DebtPrefAggList[key].Include = false;                                
                            remove.Add(ovp.Key);
                        }
                    }
                }

                // Remove from list
                if (remove.Count > 0)
                {
                    foreach (string i in remove)
                        OutcomesObj.SeriesOutcomeList.Remove(i);

                    OutcomesObj.ResetOutcomesList();
                }

                // Added another pass on the exercisable objects
                // to handle removeall from preferreds above

                // If exercise list contains delta then include
                if (ExercisesObj.ExerciseList.ContainsKey(v.Key))
                {
                    e = ExercisesObj.ExerciseList[v.Key];
                    e.Include = true;
                }

                PricePerCommonShare = PPSCalc(PricePerCommonShare, PricePerCommonShare);

                // Check if common exercise was successful
                if (e != null)
                {
                    decimal price = e.Price;
                    decimal ppcs = PricePerCommonShare;

                    //if (e.Price > PricePerCommonShare)
                    if (price >= ppcs)
                    {
                        //We are done remove from list and exit
                        e.Include = false;
                        exSuccess = false;
                    }
                }

                //End New Code

                // Reset common price if failed
                if (!exSuccess)
                {
                    PricePerCommonShare = prevPricePerCommonShare;
                    //                    break;
                }
            }
        }

        private decimal PPSCalc(decimal curSpps, decimal curPpps)
        {
            bool bFound = false;
            decimal spps = curSpps;
            decimal ppps = curPpps;

            int loops = 0;

            while (!bFound)
            {
                CalulateOutcomeTotals(spps);

                if (TotalCommonAfterConversions > 0)
                    spps = totalAvailableToCommon / TotalCommonAfterConversions;

                bFound = (Math.Round(spps, 10, MidpointRounding.AwayFromZero) == Math.Round(ppps, 10, MidpointRounding.AwayFromZero));

                // Added this logic to handle large cap infinite loop
                // issues. The 20 is to make sure that we don't introduce this
                // fix until after many tries have passed.  Might need to remove it
                // at some point if the issue re-appears.
                //if (spps < 0 && loops > 20)
                if (spps < 0)
                    spps = (decimal).0000000000000000000001;

                ppps = spps;


                if (!bFound)
                {
                    loops++;

                    if (loops > 100)
                        break;

                    if (!Scenario.AllCOStatic)
                    {
                        // Reset carveout after every loop
                        // so that new carveout is not based on old
                        adjustments.TotalCarveOut = 0;
                        adjustments.RecalcTAEV();

                        // Handle the carveout
                        HandleCarveout();
                    }
                }
            }
            return spps;
        }

        private decimal HandleLiquidationCarveout(decimal curTAEV)
        {
            decimal cpGroupTotal = 0;

            // Add carveout back to tAEV for pass out
            //            curTAEV += Scenario.CarveOutTotal;

            // pass out carveout first
            HandleCarveout();

            // Sum total carveout amount
            foreach (OutcomeScenarioCarveOut co in Scenario.CarveOuts)
                cpGroupTotal += co.TotalAdjustment;

            // pass out carveout by %
            decimal totalCOAlloc = 0;

            // If carveout is more than remaining
            foreach (OutcomeScenarioCarveOut co in Scenario.CarveOuts)
            {
                if (curTAEV < cpGroupTotal)
                {
                    decimal totAdj = 0;
                    if (cpGroupTotal > 0)
                        totAdj = co.TotalAdjustment / cpGroupTotal;

                    if ((totAdj * curTAEV) < 0)
                        totalCOAlloc += co.AllocationAmount = 0;
                    else
                        totalCOAlloc += co.AllocationAmount = totAdj * curTAEV;
                }
                else
                    totalCOAlloc += co.AllocationAmount = co.TotalAdjustment;
            }

            adjustments.TotalCarveOut = totalCOAlloc;

            curTAEV -= totalCOAlloc;

            return curTAEV;
        }

        private decimal GetGrpTotals(bool firstPass, List<Outcome> grpOutcomes, SortedList<decimal, Outcome> warList, int i, SortedList<decimal, Outcome> debtList, out decimal curDebtAdjust, out decimal curWarAdjust)
        {
            decimal grpTotal = 0;
            curDebtAdjust = 0;
            curWarAdjust = 0;

            foreach (KeyValuePair<string, Outcome> v in outcomes.SeriesOutcomeList)
            {
                Outcome o = v.Value;

                if (o.IsPrefered)
                {
                    if (o.Seniority == i)
                    {
                        grpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                        grpOutcomes.Add(o);
                    }

                }
            }

            // Loop through all warrant to preferred and sum to group totals
            foreach (KeyValuePair<string, Outcome> v in OutcomesObj.WarrantOutcomeList)
            {
                Outcome o = v.Value;
                o.CalculateTotals(true);
                if (o.IsPrefered)
                {
                    if ((o.Seniority == i) && (o.Delta < 0))
                    {
                        grpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                        if (!warList.ContainsKey((decimal)o.Delta))
                            warList.Add((decimal)o.Delta, o);

                        string key = OutcomesObj.BuildConvertsKey(o);
                        curWarAdjust += ExercisesObj.WarrantPrefAggList[key].Amount;
                    }
                }
            }

            // Loop through all debts to preferred and sum to group totals
            foreach (KeyValuePair<string, Outcome> v in OutcomesObj.ConOutcomeList)
            {
                Outcome o = v.Value;
                o.CalculateTotals(true);

                if (o.IsPrefered)
                {
                    if (o.Seniority == i)
                    {
                        string key = OutcomesObj.BuildConvertsKey(o);
                        if (o.Delta < 0)
                        {
                            grpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                            if (!debtList.ContainsKey((decimal)o.Delta))
                                debtList.Add((decimal)o.Delta, o);

                            //                            curDebtAdjust += AdjustmentsObj.DebtDetailPref[(decimal)o.FromPrice].OustandingDebtValue - ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                            curDebtAdjust += ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                        }
                        /*                        else
												{
													// Remove oustanding debt from TAEV because it does not convert so full debt needs to be removed/paid
													curDebtAdjust += AdjustmentsObj.DebtDetailPref[(decimal)o.FromPrice].OustandingDebtValue;
												}*/
                    }
                    /*                    else
										{
											// Add no seniority groups debt outstanding
											if (firstPass)
											{
												curDebtAdjust += AdjustmentsObj.DebtDetailPref[(decimal)o.FromPrice].OustandingDebtValue;
											}
										}*/
                }
            }

            return grpTotal;
        }

        private decimal HandleFullyFunded(List<Outcome> grpOutcomes, SortedList<decimal, Outcome> warList, SortedList<decimal, Outcome> debtList)
        {
            decimal curPoTotal = 0;

            foreach (Outcome o in grpOutcomes)
            {
                o.PoTotal = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                o.PoDividend = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionDividend : o.LpDividends;
                o.PoPreference = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionBasePreference : o.LpBasePreference;
                o.LiquidationDecision = (o.RedemptionTotal > o.LpTotal) ? OptDecision.Redemption : OptDecision.Liquidation;
                o.IncludeInLiq = true;
                curPoTotal += o.PoTotal;
            }

            foreach (KeyValuePair<decimal, Outcome> v in warList)
            {
                Outcome o = v.Value;
                o.PoTotal = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                o.PoDividend = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionDividend : o.LpDividends;
                o.PoPreference = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionBasePreference : o.LpBasePreference;
                o.LiquidationDecision = (o.RedemptionTotal > o.LpTotal) ? OptDecision.Redemption : OptDecision.Liquidation;
                o.IncludeInLiq = true;
                curPoTotal += o.PoTotal;
            }

            foreach (KeyValuePair<decimal, Outcome> v in debtList)
            {
                Outcome o = v.Value;
                o.PoTotal = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                o.PoDividend = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionDividend : o.LpDividends;
                o.PoPreference = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionBasePreference : o.LpBasePreference;
                o.LiquidationDecision = (o.RedemptionTotal > o.LpTotal) ? OptDecision.Redemption : OptDecision.Liquidation;
                o.IncludeInLiq = true;
                curPoTotal += o.PoTotal;
            }


            return curPoTotal;
        }
        private decimal HandlePartiallyFunded(List<Outcome> grpOutcomes, SortedList<decimal, Outcome> warList, decimal curTAEV, SortedList<decimal, Outcome> debtList, bool firstPass, int seniority)
        {
            decimal grpTotal = 0;
            //            decimal totalDebtAdjust = AdjustmentsObj.DebtVal;

            // Get percentages with warrants
            decimal prefTotal = 0;
            foreach (Outcome o in grpOutcomes)
                prefTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;

            // NOTE:  Convertible debt adjustments happened prior to this call
            foreach (KeyValuePair<decimal, decimal> dv in ExercisesObj.DeltaList)
            {
                decimal curGrpTotal = prefTotal;

                // Get percentages with warrants
                foreach (KeyValuePair<decimal, Outcome> v in warList)
                {
                    Outcome o = v.Value;

                    if (o.Delta <= dv.Value)
                    {
                        if (((o.Delta < dv.Value) && (o.IncludeInLiq)) || (o.Delta == dv.Value))
                            curGrpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                    }
                }

                foreach (KeyValuePair<decimal, Outcome> v in debtList)
                {
                    Outcome o = v.Value;

                    if (o.Delta <= dv.Value)
                    {
                        if (((o.Delta < dv.Value) && (o.IncludeInLiq)) || (o.Delta == dv.Value))
                            curGrpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
                    }
                }

                // Get percentages with warrants
                foreach (Outcome o in grpOutcomes)
                    o.PoPercentage = (curGrpTotal > 0) ? ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / curGrpTotal : 0;

                // Add Percentages for warrants
                foreach (KeyValuePair<decimal, Outcome> v in warList)
                {
                    Outcome o = v.Value;
                    if (o.Delta <= dv.Value)
                    {
                        if (((o.Delta < dv.Value) && (o.IncludeInLiq)) || (o.Delta == dv.Value))
                            o.PoPercentage = (curGrpTotal > 0) ? ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / curGrpTotal : 0;
                    }
                }

                // Add Percentages for Debts
                foreach (KeyValuePair<decimal, Outcome> v in debtList)
                {
                    Outcome o = v.Value;
                    if (o.Delta <= dv.Value)
                    {
                        if (((o.Delta < dv.Value) && (o.IncludeInLiq)) || (o.Delta == dv.Value))
                            o.PoPercentage = (curGrpTotal > 0) ? ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / curGrpTotal : 0;
                    }
                }

                // Iterate through warrants testing for inclusion
                foreach (KeyValuePair<decimal, Outcome> v in warList)
                {
                    Outcome o = v.Value;

                    if (o.Delta == dv.Value)
                    {
                        string key = OutcomesObj.BuildConvertsKey(o);
                        Exercise e = ExercisesObj.WarrantPrefAggList[key];

                        // Temp add proceeds
                        curTAEV += e.Amount;
                        if ((o.PoPercentage * curTAEV) > e.Amount)
                        {
                            o.IncludeInLiq = true;
                            //                            curTAEV += e.Amount;
                        }
                        else
                        {
                            o.IncludeInLiq = false;
                            curTAEV -= e.Amount;
                        }
                    }
                }


                // Iterate through debts testing for inclusion
                foreach (KeyValuePair<decimal, Outcome> v in debtList)
                {
                    Outcome o = v.Value;

                    if (o.Delta == dv.Value)
                    {
                        string key = OutcomesObj.BuildConvertsKey(o);
                        Exercise e = ExercisesObj.DebtPrefAggList[key];

                        // Temp add the proceeds
                        curTAEV += ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                        if ((o.PoPercentage * curTAEV) > e.ConAvailableToConvert)
                        {
                            o.IncludeInLiq = true;
                            // Remove diff of outstanding and available from TAEV
                            //                            curTAEV -= AdjustmentsObj.DebtDetailPref[(decimal)o.FromPrice].OustandingDebtValue - ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                            //curTAEV += ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;
                        }
                        else
                        {
                            // Remove outstanding debt amount from TAEV as it will have to be
                            // paid prior
                            o.IncludeInLiq = false;
                            curTAEV -= ExercisesObj.DebtPrefAggList[key].ConAvailableToConvert;

                            /*
							curTAEV -= AdjustmentsObj.DebtDetailPref[(decimal)o.FromPrice].OustandingDebtValue;
							if (firstPass)
								totalDebtAdjust -= AdjustmentsObj.DebtDetailPref[(decimal)o.FromPrice].OustandingDebtValue;
							 */
                        }
                    }
                }
            }

            // If we are in the first pass then we need to consider all outstanding debt amounts
            /*            if (firstPass)
						{
							curTAEV -= totalDebtAdjust;
						}*/

            decimal curPoTotal = 0;
            grpTotal = prefTotal;

            foreach (KeyValuePair<decimal, Outcome> v in warList)
            {
                Outcome o = v.Value;

                if (o.IncludeInLiq)
                    grpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
            }

            foreach (KeyValuePair<decimal, Outcome> v in debtList)
            {
                Outcome o = v.Value;

                if (o.IncludeInLiq)
                    grpTotal += (o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
            }

            // Add the final seniority group total
            if (GrpTotal.ContainsKey(seniority))
                GrpTotal[seniority] = grpTotal;
            else
                GrpTotal.Add(seniority, grpTotal);

            foreach (Outcome o in grpOutcomes)
                o.PoPercentage = (grpTotal > 0) ? ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / grpTotal : 0;

            // Add Percentages for warrants
            foreach (KeyValuePair<decimal, Outcome> v in warList)
            {
                Outcome o = v.Value;
                if (o.IncludeInLiq)
                    o.PoPercentage = (grpTotal > 0) ? ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / grpTotal : 0;
            }

            // Add Percentages for Debts
            foreach (KeyValuePair<decimal, Outcome> v in debtList)
            {
                Outcome o = v.Value;
                if (o.IncludeInLiq)
                    o.PoPercentage = (grpTotal > 0) ? ((o.RedemptionTotal >= o.LpTotal) ? o.RedemptionTotal : o.LpTotal) / grpTotal : 0;
            }

            foreach (Outcome o in grpOutcomes)
            {
                o.LiquidationDecision = OptDecision.ProRata;
                o.PoTotal = o.PoPercentage * ((grpTotal > curTAEV) ? curTAEV : grpTotal);

                // We are actually fully funded
                if (grpTotal <= curTAEV)
                {
                    o.PoDividend = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionDividend : o.LpDividends;
                    o.PoPreference = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionBasePreference : o.LpBasePreference;

                    o.LiquidationDecision = (o.RedemptionTotal > o.LpTotal) ? OptDecision.Redemption : OptDecision.Liquidation;
                }
                else
                {
                    o.PoDividend = 0;
                    o.PoPreference = 0;

                    if (GrpPayout.ContainsKey(seniority))
                        GrpPayout[seniority] += o.PoTotal;
                    else
                        GrpPayout.Add(seniority, o.PoTotal);
                }
                curPoTotal += o.PoTotal;
                o.IncludeInLiq = true;
            }

            foreach (KeyValuePair<decimal, Outcome> v in warList)
            {
                Outcome o = v.Value;
                if (o.IncludeInLiq)
                {
                    o.LiquidationDecision = OptDecision.ProRata;
                    o.PoTotal = o.PoPercentage * ((grpTotal > curTAEV) ? curTAEV : grpTotal);
                    if (grpTotal <= curTAEV)
                    {
                        o.PoDividend = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionDividend : o.LpDividends;
                        o.PoPreference = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionBasePreference : o.LpBasePreference;
                        o.LiquidationDecision = (o.RedemptionTotal > o.LpTotal) ? OptDecision.Redemption : OptDecision.Liquidation;
                    }
                    else
                    {
                        o.PoDividend = 0;
                        o.PoPreference = 0;

                        if (GrpPayout.ContainsKey(seniority))
                            GrpPayout[seniority] += o.PoTotal;
                        else
                            GrpPayout.Add(seniority, o.PoTotal);
                    }

                    curPoTotal += o.PoTotal;
                }
            }

            foreach (KeyValuePair<decimal, Outcome> v in debtList)
            {
                Outcome o = v.Value;
                if (o.IncludeInLiq)
                {
                    o.LiquidationDecision = OptDecision.ProRata;
                    o.PoTotal = o.PoPercentage * ((grpTotal > curTAEV) ? curTAEV : grpTotal);
                    if (grpTotal <= curTAEV)
                    {
                        o.PoDividend = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionDividend : o.LpDividends;
                        o.PoPreference = (o.RedemptionTotal > o.LpTotal) ? o.RedemptionBasePreference : o.LpBasePreference;
                        o.LiquidationDecision = (o.RedemptionTotal > o.LpTotal) ? OptDecision.Redemption : OptDecision.Liquidation;
                    }
                    else
                    {
                        o.PoDividend = 0;
                        o.PoPreference = 0;

                        if (GrpPayout.ContainsKey(seniority))
                            GrpPayout[seniority] += o.PoTotal;
                        else
                            GrpPayout.Add(seniority, o.PoTotal);
                    }

                    curPoTotal += o.PoTotal;
                }
            }

            return Math.Round(curTAEV, 6, MidpointRounding.AwayFromZero) - Math.Round(curPoTotal, 6, MidpointRounding.AwayFromZero);
        }
        private void HandleNoFunding(List<Outcome> grpOutcomes, SortedList<decimal, Outcome> warList, SortedList<decimal, Outcome> debtList)
        {
            foreach (Outcome o in grpOutcomes)
            {
                o.LiquidationDecision = OptDecision.OutMoney;
                o.PoTotal = 0;
                o.IncludeInLiq = false;
            }

            foreach (KeyValuePair<decimal, Outcome> v in warList)
            {
                Outcome o = v.Value;
                o.LiquidationDecision = OptDecision.OutMoney;
                o.PoTotal = 0;
                o.IncludeInLiq = false;
            }

            foreach (KeyValuePair<decimal, Outcome> v in debtList)
            {
                Outcome o = v.Value;
                o.LiquidationDecision = OptDecision.OutMoney;
                o.PoTotal = 0;
                o.IncludeInLiq = false;
            }
        }

        [Transaction]
        public Dictionary<string, decimal> BuildCODebtAlloc()
        {
            Dictionary<string, decimal> PercentTotal = new Dictionary<string, decimal>();
            Dictionary<string, decimal> PercentReturn = new Dictionary<string, decimal>();

            decimal total = 0;
            foreach (OutcomeScenarioCarveOut oc in Scenario.CarveOuts)
            {
                decimal curTotal = oc.GetAdjustmentAmount(EnterpriseValue, DistE, outcomes.SeriesList);
                total += curTotal;
                PercentTotal.Add(oc.SecuritySeriesID, curTotal);
            }

            foreach (KeyValuePair<string, DebtDetail> kvp in AdjustmentsObj.DebtAggBySeries)
            {
                decimal curTotal = kvp.Value.OustandingDebtValue;
                total += curTotal;
                PercentTotal.Add(kvp.Key, curTotal);
            }
            foreach (KeyValuePair<string, DebtDetail> kvp in AdjustmentsObj.DebtAggPrefBySeries)
            {
                decimal curTotal = kvp.Value.OustandingDebtValue;
                total += curTotal;
                PercentTotal.Add(kvp.Key, curTotal);
            }

            foreach (KeyValuePair<string, decimal> kvp in PercentTotal)
            {
                PercentReturn.Add(kvp.Key, (kvp.Value / total));
            }

            return PercentReturn;
        }


        [Transaction]
        public BreakPointTypes GetCurrentBPType(string key)
        {
            BreakPointTypes bpType = BreakPointTypes.OutMoney;

            Outcome o = OutcomesObj.FindOutcome(key);

            // If we are in liquidation convert to correct breakpoint
            if (Liquidation)
            {
                if (o.LiquidationDecision == OptDecision.OutMoney)
                    bpType = BreakPointTypes.OutMoney;
                else if (o.LiquidationDecision == OptDecision.ProRata)
                    bpType = BreakPointTypes.ProRata;
                else if (o.LiquidationDecision == OptDecision.Redemption)
                    bpType = BreakPointTypes.Redemption;
                else if (o.LiquidationDecision == OptDecision.Liquidation)
                    bpType = BreakPointTypes.Liquidation;
            }
            else
            {
                if (o.CalcChoice == CalcChoice.Convert)
                    bpType = BreakPointTypes.Convert;
                else if (o.CalcChoice == CalcChoice.Liquidation)
                    bpType = BreakPointTypes.Liquidation;
                else if (o.CalcChoice == CalcChoice.Redeem)
                    bpType = BreakPointTypes.Redemption;

                //Check caps
                if (o.SeriesCap != null && o.CalcChoice == CalcChoice.Convert)
                {
                    if (o.SeriesCapChoice == CapChoice.CapDividend)
                        bpType = BreakPointTypes.CapTotalPlusDiv;
                    else if (o.SeriesCapChoice == CapChoice.CappedTotal)
                        bpType = BreakPointTypes.CapTotal;
                    else if (o.SeriesCapChoice == CapChoice.Convert)
                        bpType = BreakPointTypes.CapConvert;
                    else if (o.SeriesCapChoice == CapChoice.ConvertBelowCap)
                        bpType = BreakPointTypes.ConvertBelowCap;
                    else if (o.SeriesCapChoice == CapChoice.ConvertPlusDiv)
                        bpType = BreakPointTypes.CapConvertPlusDiv;


                }
            }

            // Check if warrant to pref or debt to pref
            if (ExercisesObj.WarrantPrefAggList.ContainsKey(key))
            {
                if (!ExercisesObj.WarrantPrefAggList[key].Include)
                    bpType = BreakPointTypes.OutMoney;
            }
            if (ExercisesObj.DebtPrefAggList.ContainsKey(key))
            {
                if (!ExercisesObj.DebtPrefAggList[key].Include)
                    bpType = BreakPointTypes.OutMoney;
            }
            return bpType;
        }

        public decimal DistERaw
        {
            get
            {
                decimal de = 0;
                de = adjustments.TotalAdjustedEnterpriseValue;

                if (Liquidation)
                {
                    de += ExercisesObj.TotalProceedsFromWarPrefInclude;
                }
                else
                {
                    de += ExercisesObj.TotalProceedsFromOptInclude;
                    de += ExercisesObj.TotalProceedsFromWarInclude;
                    de += ExercisesObj.TotalProceedsFromWarPrefInclude;
                }

                return de;
            }
        }

        [Transaction]
        public bool CheckForConvert(Dictionary<string, MinMaxEV> sMax, Dictionary<string, Dictionary<decimal, MinMaxEV>> eMax, decimal minEV, string seriesKey, decimal? price, SecurityIssueTypes? issType, Dictionary<string, string> seriesNames, bool toCommon, string intoID, ref BreakPointTypes curBPType)
        {
            bool convert = true;

            // Check the preferred
            if (issType == null || issType == SecurityIssueTypes.PreferredStock || issType == SecurityIssueTypes.PreferredUnits)
            {

                if (seriesKey != null)
                {
                    Outcome o = null;

                    o = OutcomesObj.FindOutcome(seriesKey);

                    if (!seriesNames.ContainsKey(seriesKey))
                        seriesNames.Add(seriesKey, o.SeriesName);

                    if (o.IsPrefered)
                    {
                        BreakPointTypes bpType = GetCurrentBPType(seriesKey);
                        curBPType = bpType;
                        if (bpType != BreakPointTypes.Convert && bpType != BreakPointTypes.CapConvert && bpType != BreakPointTypes.CapConvertPlusDiv)
                        {
                            if (!o.IsRedeemable)
                            {
                                convert = false;
                            }
                            else
                            {
                                if (bpType != BreakPointTypes.Redemption)
                                    convert = false;
                            }
                        }
                    }
                }
                else
                {
                    foreach (KeyValuePair<string, Outcome> v in OutcomesObj.SeriesChoiceList)
                    {
                        Outcome o = v.Value;
                        string key = v.Key;
                        string intoKey = v.Key;

                        // add it the the series max list
                        if (o.FromID != null)
                        {
                            key += "|" + o.FromPrice;
                            intoKey = o.SeriesID + "|" + o.FromPrice;
                        }

                        if (!seriesNames.ContainsKey(key))
                            seriesNames.Add(key, o.SeriesName);

                        if (o.IsPrefered)
                        {
                            BreakPointTypes bpType = GetCurrentBPType(intoKey);
                            curBPType = bpType;

                            if (bpType != BreakPointTypes.Convert && bpType != BreakPointTypes.CapConvert && bpType != BreakPointTypes.CapConvertPlusDiv)
                            {
                                if (!o.IsRedeemable)
                                {
                                    convert = false;
                                    //break;
                                    continue;
                                }
                                else
                                {
                                    if (bpType != BreakPointTypes.Redemption)
                                    {
                                        convert = false;
                                        continue;
                                    }
                                    else
                                    {
                                        // add it the the series max list
                                        if (!sMax.ContainsKey(key))
                                        {
                                            sMax.Add(key, new MinMaxEV(minEV, EnterpriseValue, o.IssueType, true, null, true, intoKey));
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (sMax != null)
                                {
                                    if (!sMax.ContainsKey(key))
                                    {
                                        sMax.Add(key, new MinMaxEV(minEV, EnterpriseValue, o.IssueType, true, null, false, intoKey));
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (issType == null || (issType == SecurityIssueTypes.ConDebt) || (issType == SecurityIssueTypes.OptionPlan) || (issType == SecurityIssueTypes.StockAppreciationRight) || (issType == SecurityIssueTypes.Warrant))
            {
                // If we have a price we are checking a single exercisable object so just look it up
                if (price != null)
                {
                    // If it is to common we can look it up in the Exercises list
                    if (toCommon)
                    {
                        // We have a price so get it and check it and be done
                        if (!Exercises[(decimal)price].Include)
                        {
                            convert = false;
                        }
                    }
                    else
                    {
                        string key = intoID.ToString() + "|" + price.ToString();

                        // Preferred warrant so look up in pref list
                        if (issType == SecurityIssueTypes.Warrant)
                        {
                            if (!ExercisesObj.WarrantPrefAggList[key].Include)
                            {
                                convert = false;
                            }
                        }
                        if (issType == SecurityIssueTypes.ConDebt)
                        {
                            if (!ExercisesObj.DebtPrefAggList[key].Include)
                            {
                                convert = false;
                            }
                        }
                    }
                }
                else
                {
                    // Check options
                    //foreach (KeyValuePair<decimal, Exercise> v in ExercisesOptions)
                    //{
                    //    Exercise e = v.Value;

                    //    if (!Exercises[e.Price].Include)
                    //    {
                    //        convert = false;
                    //        continue;
                    //    }
                    //    else
                    //    {
                    //        if (eMax != null)
                    //            AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.OptionPlan, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                    //    }
                    //}

                    foreach (KeyValuePair<string, Exercise> v in ExercisesOptionsFull)
                    {
                        Exercise e = v.Value;

                        if (!Exercises[e.Price].Include)
                        {
                            convert = false;
                            continue;
                        }
                        else
                        {
                            if (eMax != null)
                                AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.OptionPlan, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                        }
                    }

                    // Check all warrants
                    foreach (KeyValuePair<decimal, Exercise> v in ExercisesWarrants)
                    {
                        Exercise e = v.Value;

                        if (!Exercises[e.Price].Include)
                        {
                            convert = false;
                            break;
                        }
                        else
                        {
                            if (eMax != null)
                                AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.Warrant, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                        }
                    }

                    // Check all warrants to preferred
                    foreach (KeyValuePair<string, Exercise> v in ExercisesObj.WarrantPrefAggList)
                    {
                        Exercise e = v.Value;

                        string key = ExercisesObj.BuildConvertsKey(e);

                        Outcome o = OutcomesObj.FindOutcome(key);
                        // We are not interested in redeemable and this should never happen but
                        if (!o.IsRedeemable)
                        {

                            if (!ExercisesObj.WarrantPrefAggList[key].Include)
                            {
                                convert = false;
                                continue;
                            }
                            else
                            {
                                if (eMax != null)
                                    AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.Warrant, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                            }
                        }
                    }

                    // Check debt
                    foreach (KeyValuePair<decimal, Exercise> v in ExercisesDebt)
                    {
                        Exercise e = v.Value;

                        if (!Exercises[e.Price].Include)
                        {
                            convert = false;
                            continue;
                        }
                        else
                        {
                            if (eMax != null)
                                AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.ConDebt, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                        }
                    }

                    // Check all debts to preferred
                    foreach (KeyValuePair<string, Exercise> v in ExercisesObj.DebtPrefAggList)
                    {
                        Exercise e = v.Value;

                        string key = ExercisesObj.BuildConvertsKey(e);

                        Outcome o = OutcomesObj.FindOutcome(key);
                        // We are not interested in redeemable and this should never happen but
                        if (!o.IsRedeemable)
                        {
                            if (!ExercisesObj.DebtPrefAggList[key].Include)
                            {
                                convert = false;
                                continue;
                            }
                            else
                            {
                                if (eMax != null)
                                    AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.ConDebt, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                            }
                        }
                    }

                    // Check sars
                    foreach (KeyValuePair<decimal, Exercise> v in ExercisesSARS)
                    {
                        Exercise e = v.Value;
                        if (!Exercises[e.Price].Include)
                        {
                            convert = false;
                            continue;
                        }
                        else
                        {
                            if (eMax != null)
                                AddExerciseMaxEV(eMax, minEV, e.Price, e.SeriesID, SecurityIssueTypes.StockAppreciationRight, e.SeriesName, seriesNames, e.ConvertsToCommon, e.ConvertsInto);
                        }
                    }

                }
            }
            return convert;
        }

        [Transaction]
        public void AddExerciseMaxEV(Dictionary<string, Dictionary<decimal, MinMaxEV>> eMax, decimal minEV, decimal price, string seriesID, SecurityIssueTypes issType, string seriesName, Dictionary<string, string> seriesNames, bool toCommon, string intoID)
        {
            // Add to the exericse max list of not exists
            if (!eMax.ContainsKey(seriesID))
            {
                Dictionary<decimal, MinMaxEV> priceDict = new Dictionary<decimal, MinMaxEV>();
                priceDict.Add(price, new MinMaxEV(minEV, EnterpriseValue, issType, toCommon, intoID, false, null));
                eMax.Add(seriesID, priceDict);

                if (!seriesNames.ContainsKey(seriesID.ToString()))
                    seriesNames.Add(seriesID.ToString(), seriesName);

            }
            else
            {
                // Series exists so check if current price exists
                Dictionary<decimal, MinMaxEV> priceDict = eMax[seriesID];
                if (!priceDict.ContainsKey(price))
                {
                    priceDict.Add(price, new MinMaxEV(minEV, EnterpriseValue, issType, toCommon, intoID, false, null));
                }
            }
        }



    }
}
