
//using CapControls.ClientData;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
//using Telerik.Web.UI;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.DataProcedures;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.Interfaces.Persistence;
using NewRelic.Api.Agent;
using EM.Utilities.Extensions;

namespace EM.BusinessLogic.CapControls.Common.AnalyticsCalc
{
    public enum BreakPointTypes { OutMoney = 1, ProRata = 2, Redemption = 3, Liquidation = 4, Convert = 5, DebtPaid = 6, ConvertBelowCap = 7, CapTotal = 8, CapTotalPlusDiv = 9, CapConvert = 10, CapConvertPlusDiv = 11, ConvertExercise = 12 }

    [Serializable()]
    public class InvFairValueDetail
    {
        private decimal _conversionFactor;
        public double? Cost { get; set; }
        public double? OrgPrice { get; set; }
        public decimal ConversionFactor
        {
            get { return _conversionFactor; }
            set
            {
                //	Ensure conversion factor cannot be 0
                if (value != 0)
                    _conversionFactor = value;
            }
        }
        public double FairValue { get; set; }
        public double FairValueAI { get { return FairValue * (double)_conversionFactor; } }
        public double Shares { get; set; }
        public double AggValue { get { return (UseConversionRatio ? FairValueAI : FairValue) * Shares; } }
        public string SeriesName { get; set; }
        public string InvestorName { get; set; }
        public int SeriesID { get; set; }
        public bool UseConversionRatio { get; set; }
        public SecurityIssueTypes IssType { get; set; }
        public int ParentAffiliateID { get; set; }
        public int ChildAffiliateID { get; set; }
        public bool UseStoredFairValue { get; set; }

        //	Make sure any overloaded call this
        public InvFairValueDetail() { _conversionFactor = 1m; }
        public InvFairValueDetail(double? orgPrice, double fv, double shares, string serName, string invName, int seriesID, double? cost, SecurityIssueTypes isType)
            : this()
        {
            OrgPrice = orgPrice;
            FairValue = fv;
            Shares = shares;
            SeriesName = serName;
            InvestorName = invName;
            SeriesID = seriesID;
            Cost = cost;
            IssType = isType;
        }

        public InvFairValueDetail(DataRow row)
        {
            if (DataAccess.IsColumnAvailable(row, "OrgPrice", true))
                OrgPrice = Convert.ToDouble(row["OrgPrice"]);
            if (DataAccess.IsColumnAvailable(row, "FairValue", true))
                FairValue = Convert.ToDouble(row["FairValue"]);
            if (DataAccess.IsColumnAvailable(row, "Shares", true))
                Shares = Convert.ToDouble(row["Shares"]);
            if (DataAccess.IsColumnAvailable(row, "securitySeriesId", true))
                SeriesID = Convert.ToInt32(row["securitySeriesId"]);
            if (DataAccess.IsColumnAvailable(row, "childInvestorID", true))
                ChildAffiliateID = Convert.ToInt32(row["childInvestorID"]);
        }
    }
    [Serializable()]
    public class SeriesFairValueDetail
    {
        private decimal _conversionFactor;
        public double? Cost { get; set; }
        public double? OrgPrice { get; set; }
        public decimal ConversionFactor
        {
            get { return _conversionFactor; }
            set
            {
                //	Ensure conversion factor cannot be 0
                if (value != 0)
                    _conversionFactor = value;
            }
        }
        public double FairValue { get; set; }
        public double FairValueAI { get { return FairValue * (double)_conversionFactor; } }
        public double Shares { get; set; }
        public double AggValue { get { return (UseConversionRatio ? FairValueAI : FairValue) * Shares; } }
        public int SeriesID { get; set; }
        public bool UseConversionRatio { get; set; }
        public DateTime? CloseDate { get; set; }
        public SecurityIssueTypes IssType { get; set; }
        public bool UseStoredFairValue { get; set; }

        //	Make sure any overloaded call this
        public SeriesFairValueDetail() { _conversionFactor = 1m; }
        public SeriesFairValueDetail(double? orgPrice, double fv, double shares, int seriesID, double? cost, SecurityIssueTypes isType)
            : this()
        {
            OrgPrice = orgPrice;
            FairValue = fv;
            Shares = shares;
            SeriesID = seriesID;
            Cost = cost;
            IssType = isType;
        }

        public SeriesFairValueDetail(DataRow row)
        {
            if (DataAccess.IsColumnAvailable(row, "OrgPrice", true))
                OrgPrice = Convert.ToDouble(row["OrgPrice"]);
            if (DataAccess.IsColumnAvailable(row, "FairValue", true))
                FairValue = Convert.ToDouble(row["FairValue"]);
            if (DataAccess.IsColumnAvailable(row, "Shares", true))
                Shares = Convert.ToDouble(row["Shares"]);
            if (DataAccess.IsColumnAvailable(row, "securitySeriesId", true))
                SeriesID = Convert.ToInt32(row["securitySeriesId"]);
        }
    }
    public class MinMaxEV
    {
        public bool ConvertToCommon { get; set; }
        public string IntoID { get; set; }
        public bool IsRedeem { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public string IntoKey { get; set; }
        public SecurityIssueTypes IssueType { get; set; }
        public List<SeriesBreakPoint> BreakPoints { get; set; }

        public MinMaxEV(decimal min, decimal max, SecurityIssueTypes issType, bool convToCom, string intoID, bool isRedeem, string intoKey)
        {
            Min = min;
            Max = max;
            IssueType = issType;
            ConvertToCommon = convToCom;
            IntoID = intoID;
            IsRedeem = isRedeem;
            IntoKey = intoKey;
        }
    }

    public class SeriesBreakPoint
    {
        public decimal EV { get; set; }
        public string SeriesKey { get; set; }
        public string SeriesName { get; set; }
        public BreakPointTypes BPType { get; set; }
        public Dictionary<string, decimal> Proceeds;
        public double VOC { get; set; }
        public double CallDelta { get; set; }
        public bool IsAPFApplied { get; set; }
        public bool IsVestMultipleApplied { get; set; }
        public string Description
        {
            get
            {
                string desc = "";

                if (BPType == BreakPointTypes.Convert)
                    desc = "Convert";
                else if (BPType == BreakPointTypes.Redemption)
                    desc = "Redemption";
                else if (BPType == BreakPointTypes.Liquidation)
                    desc = "Liquidation";
                else if (BPType == BreakPointTypes.ProRata)
                    desc = "ProRata";
                else if (BPType == BreakPointTypes.OutMoney)
                    desc = "Out of the Money";
                else if (BPType == BreakPointTypes.DebtPaid)
                    desc = "Debt Paid";
                else if (BPType == BreakPointTypes.CapConvert)
                    desc = "Cap Convert";
                else if (BPType == BreakPointTypes.CapConvertPlusDiv)
                    desc = "Cap Convert Plus Dividend";
                else if (BPType == BreakPointTypes.CapTotal)
                    desc = "Cap Total";
                else if (BPType == BreakPointTypes.CapTotalPlusDiv)
                    desc = "Cap Total Plus Dividends";
                else if (BPType == BreakPointTypes.ConvertBelowCap)
                    desc = "Cap Convert Below Cap";
                else if (BPType == BreakPointTypes.ConvertExercise)
                    desc = "Convert/Exercise";

                return desc;
            }
        }
        public double PriceCommon { get; set; }
        public SecurityIssueTypes IssueType { get; set; }

        public SeriesBreakPoint(decimal ev, string seriesKey, string seriesName, BreakPointTypes bpType, double rndDiff, bool isAPFApplied, bool isVestMultipleApplied)
        {
            EV = ev;
            SeriesKey = seriesKey;
            SeriesName = seriesName;
            BPType = bpType;
            IsAPFApplied = isAPFApplied;
            IsVestMultipleApplied = isVestMultipleApplied;
            // PER CHARLES AND DANNY, if the breakpoint is pro-rata and the EV is $1 force it to $0
            if (bpType == BreakPointTypes.ProRata && ((double)EV).CompareDouble(rndDiff))
                EV = 0;

            Proceeds = new Dictionary<string, decimal>();
        }
    }

    public class AggShareData
    {
        public double Shares { get; set; }
        public double AsIfShares { get; set; }
        public string ConvertsInto { get; set; }
        public SecurityMacTypes SecType { get; set; }
        public SecurityIssueTypes SecIssueType { get; set; }
        public double OustandingDebt { get; set; }
        public string FromKey { get; set; }
        public double CSEFairValue { get; set; }
        public double DebtPrin { get; set; }
        public bool IsAPFApplied { get; set; }
        public bool IsVestMultipleApplied { get; set; }
        public AggShareData(double shares, double asIf, string from, SecurityMacTypes secType, SecurityIssueTypes secIssueType, double outDebt, string fromKey, double outPrin, bool isAPFApplied, bool isVestMultipleApplied)
        {
            Shares = shares;
            AsIfShares = asIf;
            ConvertsInto = from;
            SecType = secType;
            SecIssueType = secIssueType;
            OustandingDebt = outDebt;
            FromKey = fromKey;
            DebtPrin = outPrin;
            IsAPFApplied = IsAPFApplied;
            IsVestMultipleApplied = isVestMultipleApplied;
        }
    }
    public class BreakPoints
    {
        public int ClientID { get; set; }
        public int ScenarioID { get; set; }
        public ICapControlsRepository CapControlsRepository { get; set; }
        public DateTime CloseDate { get; set; }


        private decimal startMaxEV = 1;
        public OutcomeScenarioForReports scenario { get; set; }

        Exercises exercises;
        public Adjustments adjustments { get; set; }
        Outcomes outcomes;
        public decimal MaxEV { get; set; }
        public decimal MaxLiq { get; set; }
        //public RadProgressContext context { get; set; }
        public int TotalCalcs { get; set; }
        public Dictionary<string, AggShareData> SharesAgg { get; set; }
        public Dictionary<string, decimal> PriceAgg { get; set; }
        public bool CatastrophicDatafailure { get; set; }
        public bool MaxBreakPointsExceeded { get; set; }
        public bool SkipProRata { get; set; }
        private double CataVal = 100000000000;
        private decimal SearchInc = 1000000000;

        // using a string in case we decide to handle
        // split decisions in the future
        private Dictionary<string, MinMaxEV> seriesMAX;
        private Dictionary<string, Dictionary<decimal, MinMaxEV>> exMAX;
        public Dictionary<string, string> SeriesNames { get; set; }
        public Dictionary<string, decimal> SeriesShares { get; set; }
        public Dictionary<string, bool> SeriesPrefWar { get; set; }
        public Dictionary<string, bool> SeriesPrefDebt { get; set; }
        private Dictionary<decimal, decimal> PriceBP;
        public List<SeriesBreakPoint> AllBreakPoints;
        private MinMaxEV NonConDebtRange;
        public SortedList<decimal, SeriesBreakPoint> AggBreakPoints;
        public Dictionary<string, decimal> ExercisePoint;
        public List<string> UniqueKeys;
        public int Round { get; set; }
        public double RndDiff { get; set; }

        private int CapTableVersionId { get; set; }

        private Dictionary<string, decimal> _conversionFactors;

        public bool CacheAnalyticsProc { get; set; }

        public BreakPoints()
        {
            Round = 2;
            RndDiff = .01;
            SkipProRata = true;

            SeriesNames = new Dictionary<string, string>();
            _conversionFactors = new Dictionary<string, decimal>();
        }

        //	Convert "key" to security series ID (or null)
        [Trace]
        private int? GetSeriesIdFromKey(string key)
        {
            int seriesId;
            string id = key.Split('|').First();
            return int.TryParse(id, out seriesId) ? seriesId : (int?)null;
        }

        //	If we have a conversion factor for the series return it, if not return 1
        [Trace]
        private decimal GetConversionFactor(string seriesId)
        {
            return !string.IsNullOrEmpty(seriesId) && _conversionFactors.ContainsKey(seriesId) ? _conversionFactors[seriesId] : 1;
        }

        //public void FindBreakPoints(AllClientData clientData = null, int capTableVersionId = CapTableVersion.DefaultVersion)
        [Transaction]
        public void FindBreakPoints(AllClientData clientData = null, int capTableVersionId = 0)
        {
            AllBreakPoints = new List<SeriesBreakPoint>();
            AggBreakPoints = new SortedList<decimal, SeriesBreakPoint>();
            ExercisePoint = new Dictionary<string, decimal>();
            UniqueKeys = new List<string>();
            SharesAgg = new Dictionary<string, AggShareData>();
            PriceAgg = new Dictionary<string, decimal>();
            CatastrophicDatafailure = false;
            MaxBreakPointsExceeded = false;

            CapTableVersionId = capTableVersionId;

            // Reset total calcs
            TotalCalcs = 0;
            MaxLiq = 0;

            // Load the data once
            //SetStatus(0, "Loading Calc Data...");
            LoadWiBaseData(1, CapTableVersionId, clientData);

            // Find the max ev
            //SetStatus(1, "Finding Break Points...");
            MaxEV = FindMaxEV();

            if (MaxEV == 0)
                CatastrophicDatafailure = true;

            if (!CatastrophicDatafailure)
            {
                // We have the max ev, the range of ev for each series, and
                // the exact convert breakpoint for each exercisable series.
                // now we need to find each break point in preferred
                FindPrefBP();
                FindNonConBP();
                FixZeroBP();
                RemoveDuplicateBP();
            }
        }

        [Transaction]
        public void RemoveDuplicateBP()
        {
            decimal? prev = null;
            decimal? cur = null;

            bool done = false;

            while (!done)
            {
                bool remove = false;
                prev = null;

                foreach (KeyValuePair<decimal, SeriesBreakPoint> kvp in AggBreakPoints)
                {
                    cur = kvp.Key;

                    // If we have a previous check current
                    if (prev != null)
                    {
                        // Check for difference less than 1 penny
                        if (((decimal)cur - (decimal)prev) <= (decimal).01)
                        {
                            remove = true;
                            break;
                        }
                    }
                    prev = cur;
                }

                if (!remove)
                    done = true;
                else
                {
                    AggBreakPoints.Remove((decimal)prev);

                    /*
					List<SeriesBreakPoint> RemoveList = new List<SeriesBreakPoint>();

					foreach (SeriesBreakPoint sbp in AllBreakPoints)
					{
						if (sbp.EV == prev && !AllBreakPoints.Any(b => b.EV == (prev - .01M) || b.EV == (prev + .01M)))
							RemoveList.Add(sbp);
					}

					foreach (SeriesBreakPoint sbp in RemoveList)
						AllBreakPoints.Remove(sbp);
                   */
                }
            }
        }

        [Transaction]
        public void FixZeroBP()
        {
            if (!AggBreakPoints.ContainsKey(0))
            {
                CapTableAnalyticsCalcEngine zeroCalc = new CapTableAnalyticsCalcEngine(ClientID, ScenarioID, CapControlsRepository);
                AddBreakPoints(0, "", "", BreakPointTypes.OutMoney, zeroCalc, 0, SecurityIssueTypes.Common);
            }
        }

        [Transaction]
        public void FindPrefBP()
        {

            CapTableAnalyticsCalcEngine wiCalc = new CapTableAnalyticsCalcEngine(ClientID, ScenarioID, CapControlsRepository);
            CapTableAnalyticsCalcEngine zeroCalc = new CapTableAnalyticsCalcEngine(ClientID, ScenarioID, CapControlsRepository);


            // Loop through each preferred and look for remaining breakpoints
            decimal maxEV = 0;
            decimal minEV = -1;
            BreakPointTypes maxCC = BreakPointTypes.Convert;
            BreakPointTypes minCC = BreakPointTypes.OutMoney;
            BreakPointTypes globalMinCC;
            BreakPointTypes? globalMinusCC;


            foreach (KeyValuePair<string, MinMaxEV> kvp in seriesMAX)
            {
                maxEV = 0;
                minEV = -1;
                decimal zeroEV = 0;

                // Check for convert from warrant or debt
                // and get convert amount -1 as zero value
                // We don't need to look earlier than the point of conversion
                if (ExercisePoint.ContainsKey(kvp.Key))
                {
                    zeroEV = ExercisePoint[kvp.Key];
                    minEV = zeroEV;
                }

                Recalc(zeroEV, zeroCalc);
                globalMinusCC = null;

                //Grab the first break point to get your starting max rang
                maxEV = kvp.Value.BreakPoints[0].EV;

                // Run a zero calc and get the global min CC
                string intoKey = kvp.Key;
                if ((kvp.Value.IntoKey != null) && (kvp.Value.IntoKey != ""))
                {
                    intoKey = kvp.Value.IntoKey;
                }

                globalMinCC = zeroCalc.GetCurrentBPType(intoKey);

                // If we have an exercise point then we have a 
                // preferred that came from a warrant or debt 
                // so we need to add the first breakpoint upon
                // conversion
                if (ExercisePoint.ContainsKey(kvp.Key))
                {
                    kvp.Value.BreakPoints.Add(new SeriesBreakPoint(zeroEV, kvp.Key, SeriesNames[kvp.Key.ToString()], globalMinCC, RndDiff, false, false));
                    AddBreakPoints(zeroEV, kvp.Key, SeriesNames[kvp.Key.ToString()], globalMinCC, wiCalc, zeroEV, kvp.Value.IssueType);
                }

                // We have our range so start searching
                bool done = false;


                // If max and min ev are the same then we are done, nothing to look for
                if ((minEV == maxEV) || (minEV > maxEV))
                    done = true;

                while (!done)
                {
                    // start the middle, round to 1 dollar per CEB
                    decimal mid = decimal.Round(((minEV + maxEV) / 2), Round, MidpointRounding.AwayFromZero);

                    if (mid < 0)
                        mid = 0;

                    // Do a minus 1 calc and a mid point calc
                    Recalc(maxEV - (decimal)RndDiff, wiCalc);
                    maxCC = wiCalc.GetCurrentBPType(intoKey);

                    // We need to save off the first minus 1 in this look
                    if (globalMinusCC == null)
                        globalMinusCC = maxCC;

                    Recalc(mid, wiCalc);
                    minCC = wiCalc.GetCurrentBPType(intoKey);

                    // If they match then we know that the current
                    // current break point type is the only one between 
                    // these two points so we need to back up again
                    // by half
                    if ((maxCC == minCC) && (maxCC == globalMinusCC))
                    {
                        // We are done, no more break points
                        if (maxCC == globalMinCC)
                            break;

                        maxEV = mid;
                    }
                    else
                    {
                        // If we hit this if then the range is so tight that we jumped it
                        // so we need to backup and look for global minus
                        if (globalMinusCC != maxCC)
                            maxCC = (BreakPointTypes)globalMinusCC;

                        globalMinusCC = null;

                        //We have found a difference so we can binary search for the maxCC 
                        // Between mid and current maxEV
                        if (mid > maxEV)
                        {
                            decimal tmp = maxEV;
                            maxEV = mid;
                            mid = tmp;
                        }


                        decimal bpEV = maxEV;

                        if (mid != maxEV)
                            bpEV = BinarySearchForType(mid, maxEV, intoKey, minCC, maxCC, wiCalc);
                        else
                            done = true;
                        //We need to add a new breakpoint to the list for this series
                        kvp.Value.BreakPoints.Add(new SeriesBreakPoint(bpEV, kvp.Key, SeriesNames[kvp.Key.ToString()], maxCC, RndDiff, false, false));
                        AddBreakPoints(bpEV, kvp.Key, SeriesNames[kvp.Key.ToString()], maxCC, wiCalc, bpEV, kvp.Value.IssueType);

                        maxEV = bpEV;
                    }
                }
            }
        }

        [Trace]
        private void AddBreakPoints(decimal ev, string key, string name, BreakPointTypes bpType, CapTableAnalyticsCalcEngine wiCalc, decimal calcEV, SecurityIssueTypes issType)
        {
            // Quist does not need pro-rata breakpoints
            if (bpType == BreakPointTypes.ProRata && SkipProRata)
                return;

            Recalc(calcEV, wiCalc);

            // Check for zero payout issues.  We are not interested in breakpoints caused by zero payouts
            // example no liquidation preference...per danny.
            if (wiCalc.OutcomesObj.SeriesChoiceList.ContainsKey(key))
            {
                Outcome o = wiCalc.OutcomesObj.SeriesChoiceList[key];

                if (o.IssueType != SecurityIssueTypes.Common && o.IssueType != SecurityIssueTypes.CommonUnits && o.IssueType != SecurityIssueTypes.RestrictedStock && o.IssueType != SecurityIssueTypes.RestrictedUnits)
                {
                    decimal total = wiCalc.Liquidation ? o.PoTotal : o.OptTotal;

                    if (total == 0)
                        return;
                }
            }

            bool isAPFApplied = false;            
            foreach (KeyValuePair<decimal, Exercise> e in wiCalc.ExercisesOptions)
            {
                if(e.Value.IsAPFApplied)
                {
                    isAPFApplied = true;
                    break;
                }                
            }

            bool isVestMultipleApplied = false;
            foreach (KeyValuePair<decimal, Exercise> e in wiCalc.ExercisesOptions)
            {                
                if (e.Value.VestTriggerMultiple > 1)
                {
                    isVestMultipleApplied = true;
                    break;
                }
            }


            // Add to complete list
            SeriesBreakPoint orgBP = new SeriesBreakPoint(ev, key, name, bpType, RndDiff, isAPFApplied, isVestMultipleApplied);
            orgBP.IssueType = issType;

            if (key != "")
                AllBreakPoints.Add(orgBP);

            // Add just proceeds to unique breakpoints
            SeriesBreakPoint sbp = null;

            // Get the price per common of exercised objects
            wiCalc.ExercisesObj.GetSeriesPriceProceeds(wiCalc.PricePerCommonShare);

            // Get existing or create new ev breakpoint
            if (!AggBreakPoints.ContainsKey(orgBP.EV))
            {
                sbp = new SeriesBreakPoint(orgBP.EV, "", "", BreakPointTypes.OutMoney, RndDiff, orgBP.IsAPFApplied, isVestMultipleApplied);
                sbp.PriceCommon = (wiCalc.PricePerCommonShare < 0) ? 0 : ((wiCalc.Liquidation) ? 0 : (double)wiCalc.PricePerCommonShare);

                AggBreakPoints.Add(orgBP.EV, sbp);

                foreach (KeyValuePair<string, Outcome> kvp in wiCalc.OutcomesObj.SeriesChoiceList)
                {
                    Outcome o = kvp.Value;

                    if (kvp.Value.FromID == null)
                    {
                        if (kvp.Value.IssueType == SecurityIssueTypes.Common || kvp.Value.IssueType == SecurityIssueTypes.CommonUnits)
                            sbp.Proceeds.Add(kvp.Key, wiCalc.Liquidation ? 0 : wiCalc.PricePerCommonShare * wiCalc.CommonShares);
                        //							sbp.Proceeds.Add(kvp.Key, Math.Round (wiCalc.Liquidation ? 0 : wiCalc.PricePerCommonShare * wiCalc.CommonShares, Round));
                        else if (kvp.Value.IssueType == SecurityIssueTypes.RestrictedStock || kvp.Value.IssueType == SecurityIssueTypes.RestrictedUnits)
                            //							sbp.Proceeds.Add(kvp.Key, wiCalc.Liquidation ? 0 : wiCalc.PricePerCommonShare * wiCalc.RestrictedCommon);
                            sbp.Proceeds.Add(kvp.Key, wiCalc.Liquidation ? 0 : wiCalc.PricePerCommonShare * o.Restricted);
                        else
                            sbp.Proceeds.Add(kvp.Key, wiCalc.Liquidation ? o.PoTotal : o.OptTotal);
                        //							sbp.Proceeds.Add(kvp.Key, Math.Round(wiCalc.Liquidation ? o.PoTotal : o.OptTotal, Round));

                        if (!UniqueKeys.Contains(kvp.Key))
                        {
                            UniqueKeys.Add(kvp.Key);
                        }
                    }
                }
                // Add warrants from preferred
                foreach (KeyValuePair<string, Outcome> kvp in wiCalc.OutcomesObj.WarrantOutcomeList)
                {
                    Outcome o = kvp.Value;

                    if (!o.IsRedeemable)
                    {
                        string wkey = o.FromID.ToString() + "|" + o.FromPrice.ToString();
                        string wkey2 = o.SeriesID.ToString() + "|" + o.FromPrice.ToString();

                        if (wiCalc.ExercisesObj.WarrantPrefAggList.Count>0 && wiCalc.ExercisesObj.WarrantPrefAggList[wkey2].Include)
                        {
                            decimal val = (wiCalc.Liquidation ? o.PoTotal : o.OptTotal) - wiCalc.ExercisesObj.WarrantPrefAggList[wkey2].Amount;

                            sbp.Proceeds.Add(wkey, val);

                            if (!SeriesPrefWar.ContainsKey(wkey))
                                SeriesPrefWar.Add(wkey, true);

                            if (!UniqueKeys.Contains(wkey))
                            {
                                UniqueKeys.Add(wkey);
                            }
                        }
                    }
                }

                // Add debt from preferred
                foreach (KeyValuePair<string, Outcome> kvp in wiCalc.OutcomesObj.ConOutcomeList)
                {
                    Outcome o = kvp.Value;

                    if (!o.IsRedeemable)
                    {
                        string wkey = o.FromID.ToString() + "|" + o.FromPrice.ToString();
                        string wkey2 = o.SeriesID.ToString() + "|" + o.FromPrice.ToString();

                        if (wiCalc.ExercisesObj.DebtPrefAggList[wkey2].Include)
                        {
                            sbp.Proceeds.Add(wkey, wiCalc.Liquidation ? o.PoTotal : o.OptTotal);
                            //sbp.Proceeds.Add(wkey, Math.Round(wiCalc.Liquidation ? o.PoTotal : o.OptTotal, Round));

                            if (!SeriesPrefDebt.ContainsKey(wkey))
                                SeriesPrefDebt.Add(wkey, true);

                            if (!UniqueKeys.Contains(wkey))
                            {
                                UniqueKeys.Add(wkey);
                            }
                        }
                    }
                }

                // Add all exerciseable to common proceeds
                foreach (KeyValuePair<string, decimal> kvp in wiCalc.ExercisesObj.AggSeriesPrice)
                {
                    sbp.Proceeds.Add(kvp.Key, kvp.Value);
                    //					sbp.Proceeds.Add(kvp.Key, Math.Round(kvp.Value, Round));

                    if (!UniqueKeys.Contains(kvp.Key))
                    {
                        UniqueKeys.Add(kvp.Key);
                    }

                    //Add the series names
                    string shortKey = kvp.Key;
                    decimal price = 0;
                    if (shortKey.IndexOf('|') > 0)
                    {
                        shortKey = shortKey.Substring(0, shortKey.IndexOf('|'));
                        price = Convert.ToDecimal(kvp.Key.Substring(kvp.Key.IndexOf('|') + 1));
                    }
                    if (!SeriesNames.ContainsKey(kvp.Key))
                    {
                        SeriesNames.Add(kvp.Key, SeriesNames[shortKey] + " @ " + price.ToString("C4"));
                        SeriesShares.Add(kvp.Key, wiCalc.ExercisesObj.AggSeriesShares[kvp.Key]);
                    }
                }

                foreach (KeyValuePair<string, DebtDetail> v in wiCalc.AdjustmentsObj.DebtAggBySeries)
                {
                    DebtDetail dd = v.Value;
                    if (dd.SecIssueType != SecurityIssueTypes.ConDebt)
                    {
                        decimal diste = decimal.Round(wiCalc.DistERaw, Round, MidpointRounding.AwayFromZero);
                        sbp.Proceeds.Add(dd.SeriesID.ToString(), (diste >= 0) ? dd.OustandingDebtValue : 0);
                        if (!UniqueKeys.Contains(dd.SeriesID.ToString()))
                        {
                            UniqueKeys.Add(dd.SeriesID.ToString());
                        }
                    }
                }
            }
        }

        [Transaction]
        public void FindNonConBP()
        {
            CapTableAnalyticsCalcEngine wiCalc = new CapTableAnalyticsCalcEngine(ClientID, ScenarioID, CapControlsRepository);

            decimal nonEV = BinarySearchForDistE(NonConDebtRange.Min, NonConDebtRange.Max, wiCalc);

            // Loop through all non-con debt and add breakpoints
            foreach (KeyValuePair<string, DebtDetail> v in wiCalc.AdjustmentsObj.DebtAggBySeries)
            {
                DebtDetail dd = v.Value;
                if (dd.SecIssueType != SecurityIssueTypes.ConDebt)
                {
                    if (dd.SecIssueType != SecurityIssueTypes.ConDebt)
                    {
                        AddBreakPoints(nonEV, dd.SeriesID.ToString(), dd.DebtDesc, BreakPointTypes.DebtPaid, wiCalc, nonEV, SecurityIssueTypes.Debt);
                    }
                }
            }
        }
        //private void SetStatus(int step, string text)
        //{
        //    if (context != null)
        //    {
        //        context.PrimaryValue = step;
        //        context.PrimaryPercent = ((decimal)step / Convert.ToDecimal(context.PrimaryTotal)) * (decimal)100;
        //        context.CurrentOperationText = text;
        //    }
        //}

        [Transaction]
        public MinMaxEV FindMaxEVRange()
        {
            // Non-Convertible debt range
            NonConDebtRange = new MinMaxEV(0, 0, SecurityIssueTypes.Debt, true, null, false, null);

            // seriesMAX contains all non-exercisable series
            seriesMAX = new Dictionary<string, MinMaxEV>();

            // exMax contains all exercisable series and each exercise price
            exMAX = new Dictionary<string, Dictionary<decimal, MinMaxEV>>();

            // Setup dummy scenario
            decimal maxEV = startMaxEV;
            decimal minEV = 0;

            bool bFound = false;

            CapTableAnalyticsCalcEngine wiCalc = new CapTableAnalyticsCalcEngine(ClientID, ScenarioID, CapControlsRepository);

            // Run max ev calc until all convert
            while (!bFound)
            {
                Recalc(maxEV, wiCalc);

                // Check for non-con debt range
                if (wiCalc.DistE > 0)
                    if (NonConDebtRange.Max == 0)
                        NonConDebtRange.Max = maxEV;

                BreakPointTypes curBPType = BreakPointTypes.Convert;
                if (!wiCalc.CheckForConvert(seriesMAX, exMAX, minEV, null, null, null, SeriesNames, true, null, ref curBPType))
                {
                    minEV = maxEV;
                    maxEV += SearchInc;
                    //					maxEV += 100000;
                }
                else
                    break;

                if (maxEV > (decimal)CataVal)
                {
                    bFound = true;
                    CatastrophicDatafailure = true;
                }
            }

            return new MinMaxEV(minEV, maxEV, SecurityIssueTypes.Common, true, null, false, null);
        }

        [Trace]
        private decimal FindMaxEV()
        {

            PriceBP = new Dictionary<decimal, decimal>();
            CapTableAnalyticsCalcEngine wiCalc = new CapTableAnalyticsCalcEngine(ClientID, ScenarioID, CapControlsRepository);

            MinMaxEV mm = FindMaxEVRange();

            if (CatastrophicDatafailure)
                return 0;

            // Loop through all exercisable and find their max EV which
            // will also be their only break point (Exercise)
            decimal curEV;
            BreakPointTypes curBPType = BreakPointTypes.Convert;
            foreach (KeyValuePair<string, Dictionary<decimal, MinMaxEV>> kvp in exMAX)
            {
                foreach (KeyValuePair<decimal, MinMaxEV> kvd in kvp.Value)
                {
                    // If converts to common Look to see if we have already found this price, if so don't re-search
                    if (kvd.Value.ConvertToCommon)
                    {
                        if (PriceBP.ContainsKey(kvd.Key))
                        {
                            curEV = PriceBP[kvd.Key];
                        }
                        else
                        {
                            curEV = BinarySearchFindMaxEV(kvd.Value.Min, kvd.Value.Max, kvp.Key.ToString(), kvd.Key, kvd.Value.IssueType, kvd.Value.ConvertToCommon, kvd.Value.IntoID, ref curBPType, wiCalc);

                            // Add to found list
                            if (!PriceBP.ContainsKey(kvd.Key))
                                PriceBP.Add(kvd.Key, curEV);
                        }
                    }
                    else
                    {
                        //Anything to preferred must be re-searched regardless of price
                        curEV = BinarySearchFindMaxEV(kvd.Value.Min, kvd.Value.Max, kvp.Key.ToString(), kvd.Key, kvd.Value.IssueType, kvd.Value.ConvertToCommon, kvd.Value.IntoID, ref curBPType, wiCalc);
                    }

                    curBPType = BreakPointTypes.ConvertExercise;

                    ExercisePoint.Add(kvp.Key.ToString() + "|" + kvd.Key.ToString(), curEV);
                    kvd.Value.BreakPoints = new List<SeriesBreakPoint>();
                    kvd.Value.BreakPoints.Add(new SeriesBreakPoint(curEV, kvp.Key.ToString(), SeriesNames[kvp.Key.ToString()], curBPType, RndDiff, false, false));

                    // Add to the break points list
                    string key = kvp.Key.ToString() + "|" + kvd.Key.ToString();
                    AddBreakPoints(curEV, key, SeriesNames[kvp.Key.ToString()] + " @ " + String.Format("{0:C2}", kvd.Key), curBPType, wiCalc, curEV, kvd.Value.IssueType);
                    if (curEV > MaxEV)
                        MaxEV = curEV;
                }
            }

            // Loop through each preferred looking for their convert breakpoint
            foreach (KeyValuePair<string, MinMaxEV> kvp in seriesMAX)
            {
                // If liquidation is greater than min then we can use max liquidation
                // because we are looking for convert and convert is always after liquidation
                decimal min = (MaxLiq > kvp.Value.Min) ? MaxLiq : kvp.Value.Min;

                if (kvp.Value.IsRedeem)
                    min = kvp.Value.Min;

                string intoKey = kvp.Key;

                if ((kvp.Value.IntoKey != null) && (kvp.Value.IntoKey != ""))
                    intoKey = kvp.Value.IntoKey;

                curEV = BinarySearchFindMaxEV(min, kvp.Value.Max, intoKey, null, kvp.Value.IssueType, kvp.Value.ConvertToCommon, kvp.Value.IntoID, ref curBPType, wiCalc);

                if (curEV > MaxEV)
                    MaxEV = curEV;

                kvp.Value.BreakPoints = new List<SeriesBreakPoint>();
                kvp.Value.BreakPoints.Add(new SeriesBreakPoint(curEV, kvp.Key, SeriesNames[kvp.Key], (kvp.Value.IsRedeem) ? BreakPointTypes.Redemption : curBPType, RndDiff, false, false));
                //				AllBreakPoints.Add(new SeriesBreakPoint(curEV, kvp.Key, SeriesNames[kvp.Key], (kvp.Value.IsRedeem) ? BreakPointTypes.Redemption : curBPType));

                AddBreakPoints(curEV, kvp.Key, SeriesNames[kvp.Key], (kvp.Value.IsRedeem) ? BreakPointTypes.Redemption : curBPType, wiCalc, curEV, kvp.Value.IssueType);
            }

            // We have max EV so lets add the break point for +1 dollar for the 
            // greater than column
            //AddBreakPoints((MaxEV + (decimal)RndDiff), "", "", BreakPointTypes.Convert, wiCalc);
            AddBreakPoints((MaxEV + (decimal)1.0), "", "", BreakPointTypes.Convert, wiCalc, MaxEV + (decimal)1.0, SecurityIssueTypes.Common);

            BuildShareAgg(wiCalc);
            return MaxEV;
        }

        [Trace]
        private decimal BinarySearchFindMaxEV(decimal min, decimal max, string seriesKey, decimal? price, SecurityIssueTypes? issType, bool toCommon, string intoID, ref BreakPointTypes curBPType, CapTableAnalyticsCalcEngine wiCalc)
        {
            bool fnd = false;
            BreakPointTypes retBPType = BreakPointTypes.Convert;

            while (!fnd)
            {
                // start the middle, round to 1 dollar per CEB
                decimal mid = decimal.Round(((min + max) / 2), Round, MidpointRounding.AwayFromZero);

                Recalc(mid, wiCalc);

                if (!wiCalc.CheckForConvert(null, null, 0, seriesKey, price, issType, SeriesNames, toCommon, intoID, ref curBPType))
                {
                    min = mid;
                }
                else
                {
                    max = mid;
                    retBPType = curBPType;
                }

                // we are done, found it to a dollar (per CEB)
                if (((double)(max - min)).CompareDouble(RndDiff))
                    break;
            }

            curBPType = retBPType;
            return max;
        }

        [Trace]
        private decimal BinarySearchForType(decimal min, decimal max, string seriesKey, BreakPointTypes bpTypeMIN, BreakPointTypes bpTypeMAX, CapTableAnalyticsCalcEngine wiCalc)
        {
            bool fnd = false;

            while (!fnd)
            {
                // start the middle, round to 1 dollar per CEB
                decimal mid = decimal.Round(((min + max) / 2), Round, MidpointRounding.AwayFromZero);

                Recalc(mid, wiCalc);

                BreakPointTypes curType = wiCalc.GetCurrentBPType(seriesKey);

                if (curType != bpTypeMAX)
                {
                    min = mid;
                }
                else
                {
                    max = mid;
                }

                // we are done, found it to a dollar (per CEB)
                if (Math.Abs((double)(max - min)) <= RndDiff)
                    break;
            }

            return max;
        }

        [Trace]
        private decimal BinarySearchForDistE(decimal min, decimal max, CapTableAnalyticsCalcEngine wiCalc)
        {
            bool fnd = false;
            decimal minDist = 0;
            decimal maxDist = 0;

            while (!fnd)
            {
                // start the middle, round to 1 dollar per CEB
                decimal mid = decimal.Round(((min + max) / 2), Round, MidpointRounding.AwayFromZero);

                Recalc(mid, wiCalc);

                decimal distE = decimal.Round(wiCalc.DistERaw, Round, MidpointRounding.AwayFromZero);

                if ((distE <= 0))
                {
                    min = mid;
                    minDist = distE;
                }
                else
                {
                    max = mid;
                    maxDist = distE;
                }

                // we are done, found it to a dollar (per CEB)
                if (((double)(max - min)).CompareDouble(RndDiff))
                    break;
            }

            if (minDist >= 0)
                return min;
            else
                return max;
        }
        
        [Trace]
        private void LoadWiBaseData(decimal ev, int capTableVersionId, AllClientData clientData = null)
        {
            scenario = new OutcomeScenarioForReports(ClientID, ScenarioID, false, clientData);
            scenario.EnterpriseValue = ev;

            if (scenario.CloseDate == DateTime.MinValue)
                scenario.CloseDate = CloseDate;

            var data = Utility.GetAnalyticsAll(CacheAnalyticsProc, ClientID, scenario.CloseDate, ScenarioID, capTableVersionId, clientData);

            SeriesNames = new Dictionary<string, string>();
            SeriesShares = new Dictionary<string, decimal>();
            SeriesPrefWar = new Dictionary<string, bool>();
            SeriesPrefDebt = new Dictionary<string, bool>();

            int t = 0;
            var outDT = data[t++];
            var warDT = data[t++];
            var exDT = data[t++];
            var debtDT = data[t++];
            var conDT = data[t++];
            var adjDT = data[t++];
            var debtDetDT = data[t++];
            var serDT = data[t++];
            foreach (DataRow row in serDT.Rows)
            {
               // if (!SeriesNames.ContainsKey(row["securitySeriesID"].ToString()))
                    SeriesNames.Add(row["securitySeriesID"].ToString(), row["name"].ToString());
            }
            // Load client data
            adjustments = new Adjustments(ClientID, ev, ScenarioID, scenario.CloseDate, true, 0, adjDT, debtDetDT, capTableVersionId, clientData);
            exercises = new Exercises(ClientID, scenario.CloseDate, adjustments, exDT, debtDT);
            outcomes = new Outcomes(ClientID, scenario.CloseDate, exercises.DeltaList, exercises, outDT, warDT, conDT, capTableVersionId, clientData);

        }

        [Trace]
        private void Recalc(decimal ev, CapTableAnalyticsCalcEngine wiCalc)
        {
            TotalCalcs++;

            wiCalc.forEV = true;
            wiCalc.OVEnterpriseValue = ev;
            wiCalc.ExitDate = scenario.CloseDate;

            adjustments.TotalCarveOut = 0;
            adjustments.EnterpriseValue = ev;
            adjustments.CalculateTotals();

            outcomes.ResetValues();
            outcomes.ClearWarrantDebtPref();
            exercises.ResetIncludeList();

            // Run calc
            wiCalc.RunCalc((int)scenario.ScenarioID, adjustments, exercises, outcomes, scenario);

            if (wiCalc.Liquidation)
                if (ev > MaxLiq)
                    MaxLiq = ev;

        }

        [Trace]
        private double erf(double x)
        {
            //A&S formula 7.1.26
            double a1 = 0.254829592;
            double a2 = -0.284496736;
            double a3 = 1.421413741;
            double a4 = -1.453152027;
            double a5 = 1.061405429;
            double p = 0.3275911;
            x = Math.Abs(x);
            double t = 1 / (1 + p * x);
            //Direct calculation using formula 7.1.26 is absolutely correct
            //But calculation of nth order polynomial takes O(n^2) operations
            //return 1 - (a1 * t + a2 * t * t + a3 * t * t * t + a4 * t * t * t * t + a5 * t * t * t * t * t) * Math.Exp(-1 * x * x);

            //Horner's method, takes O(n) operations for nth order polynomial
            return 1 - ((((((a5 * t + a4) * t) + a3) * t + a2) * t) + a1) * t * Math.Exp(-1 * x * x);
        }

        [Transaction]
        public double NORMSDIST(double z)
        {
            double sign = 1;
            if (z < 0) sign = -1;
            return 0.5 * (1.0 + sign * erf(Math.Abs(z) / Math.Sqrt(2)));
        }

        [Trace]
        private void LoadDebugData(CapTableAnalyticsCalcEngine wiCalc)
        {
            var exToIssueType = new Dictionary<ExerciseTypes, SecurityIssueTypes>()
            {
                { ExerciseTypes.ConDebt, SecurityIssueTypes.ConDebt },
                { ExerciseTypes.Option, SecurityIssueTypes.OptionPlan },
                { ExerciseTypes.SARS, SecurityIssueTypes.StockAppreciationRight },
                { ExerciseTypes.Warrant, SecurityIssueTypes.Warrant }
            };

            _debugData = wiCalc.Outcomes.Select(dbd => new SecurityDebugData()
            {
                typeName = "Outcomes",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = dbd.Value.IssueType.In(SecurityIssueTypes.PreferredStock, SecurityIssueTypes.PreferredUnits) ? (decimal?)dbd.Value.PricePerUnit : null,
                issueType = dbd.Value.IssueType
            })
            .Concat(
            wiCalc.ExercisesObj.BaseList.Select(dbd => new SecurityDebugData()
            {
                typeName = "ExercisesObj.BaseList",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = dbd.Value.Price,
                issueType = exToIssueType[dbd.Value.ExType]
            }))
            .Concat(
            wiCalc.ExercisesObj.WarrantPrefAggList.Select(dbd => new SecurityDebugData()
            {
                typeName = "ExercisesObj.WarrantPrefAggList",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = dbd.Value.Price,
                issueType = SecurityIssueTypes.Warrant
            }))
            .Concat(
            wiCalc.ExercisesObj.DebtPrefAggList.Select(dbd => new SecurityDebugData()
            {
                typeName = "ExercisesObj.DebtPrefAggList",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = dbd.Value.Price,
                issueType = SecurityIssueTypes.ConDebt
            }))
            .Concat(
            wiCalc.ExercisesSARS.Select(dbd => new SecurityDebugData()
            {
                typeName = "wiCalc.ExercisesSARS",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = dbd.Value.Price,
                issueType = SecurityIssueTypes.StockAppreciationRight
            }))
            .Concat(
            wiCalc.ExercisesDebt.Select(dbd => new SecurityDebugData()
            {
                typeName = "wiCalc.ExercisesDebt",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = dbd.Value.Price,
                issueType = SecurityIssueTypes.ConDebt
            }))
            .Concat(
            wiCalc.AdjustmentsObj.DebtDetail.Select(dbd => new SecurityDebugData()
            {
                typeName = "wiCalc.AdjustmentsObj.DebtDetail",
                seriesId = dbd.Value.SeriesID,
                seriesName = dbd.Value.SeriesName,
                price = 1.0m,
                issueType = SecurityIssueTypes.Debt
            }))
            .ToList();

        }

        [Transaction]
        public void BuildShareAgg(CapTableAnalyticsCalcEngine wiCalc)
        {
            string commonID = wiCalc.OutcomesObj.CommonSeriesID;

            //	Save off the conversion factors
            _conversionFactors = wiCalc.Outcomes.GroupBy(o => o.Value.SeriesID)
                .ToDictionary(k => k.Key, v => v.First().Value.ConvFactor);

            LoadDebugData(wiCalc);

            // if first calc build a list of all agg shares
            #region Outcomes
            foreach (KeyValuePair<string, Outcome> kvp in wiCalc.Outcomes)
            {
                Outcome o = kvp.Value;
                string key = kvp.Key;

                double share = 0;
                double shareAI = 0;

                if (o.IssueType == SecurityIssueTypes.Common || o.IssueType == SecurityIssueTypes.CommonUnits)
                    shareAI = share = (double)wiCalc.CommonShares;
                else if (o.IssueType == SecurityIssueTypes.RestrictedStock || o.IssueType == SecurityIssueTypes.RestrictedUnits)
                    //					shareAI = share = (double)wiCalc.RestrictedCommon;
                    shareAI = share = (double)o.Restricted;
                else
                {
                    if (o.IsRedeemable)
                    {
                        share = shareAI = (double)o.RedeemableShares;
                    }
                    else
                    {
                        share = (double)(o.OptCommonShares / o.ConvFactor);
                        shareAI = (double)(o.OptCommonShares);
                        share = (double)(o.orgCcpShares / o.ConvFactor);
                        shareAI = (double)(o.orgCcpShares);
                    }
                }

                if (!SharesAgg.ContainsKey(key))
                    SharesAgg.Add(key, new AggShareData(share, shareAI, "", SecurityMacTypes.Equity, o.IssueType, 0, (o.FromID != null ? o.FromID.ToString() + "|" + o.FromPrice.ToString() : ""), 0, false, false));
                else
                {
                    SharesAgg[key].Shares += share;
                    SharesAgg[key].Shares += (shareAI);
                }

                if (o.IssueType == SecurityIssueTypes.PreferredStock || o.IssueType == SecurityIssueTypes.PreferredUnits)
                {
                    if (!PriceAgg.ContainsKey(key))
                        PriceAgg.Add(key, o.PricePerUnit);
                }
            }
            #endregion Outcomes

            // if first calc build a list of all agg shares
            #region ExercisesObj.BaseList
            foreach (KeyValuePair<string, Exercise> kvp in wiCalc.ExercisesObj.BaseList)
            {
                Exercise e = kvp.Value;

                if (e.ExType == ExerciseTypes.Option || e.ExType == ExerciseTypes.Warrant || e.ExType == ExerciseTypes.SARS)
                {
                    SecurityMacTypes macType = SecurityMacTypes.Equity;

                    if (e.ExType == ExerciseTypes.Option)
                        macType = SecurityMacTypes.Option;
                    else if (e.ExType == ExerciseTypes.Warrant)
                        macType = SecurityMacTypes.Warrant;
                    else if (e.ExType == ExerciseTypes.SARS)
                        macType = SecurityMacTypes.StockAppreciationRight;

                    if (e.ConvertsToCommon)
                    {
                        string key = wiCalc.ExercisesObj.BuildFromPriceKey(e);

                        if (!SharesAgg.ContainsKey(key))
                        {
                            double shares = (double)((e.ExType == ExerciseTypes.Option || e.ExType == ExerciseTypes.Warrant) ? e.Shares : e.Rights);

                            SecurityIssueTypes secType = SecurityIssueTypes.OptionPlan;
                            if (e.ExType == ExerciseTypes.Option)
                                secType = SecurityIssueTypes.OptionPlan;
                            else if (e.ExType == ExerciseTypes.Warrant)
                                secType = SecurityIssueTypes.Warrant;
                            else if (e.ExType == ExerciseTypes.SARS)
                                secType = SecurityIssueTypes.StockAppreciationRight;
                            else if (e.ExType == ExerciseTypes.ConDebt)
                                secType = SecurityIssueTypes.ConDebt;

                            SharesAgg.Add(key, new AggShareData(shares, shares, (e.ConvertsToCommon) ? commonID : e.ConvertsInto, macType, secType, 0, "", 0, e.IsAPFApplied, e.VestTriggerMultiple > 1));
                        }
                        else
                        {
                            SharesAgg[key].Shares += (double)((e.ExType == ExerciseTypes.Option || e.ExType == ExerciseTypes.Warrant) ? e.Shares : e.Rights);
                            SharesAgg[key].AsIfShares += (double)((e.ExType == ExerciseTypes.Option || e.ExType == ExerciseTypes.Warrant) ? e.Shares : e.Rights);
                        }

                        if (!PriceAgg.ContainsKey(key))
                            PriceAgg.Add(key, e.Price);
                    }
                }
            }
            #endregion ExercisesObj.BaseList

            #region ExercisesObj.WarrantPrefAggList
            foreach (KeyValuePair<string, Exercise> kvp in wiCalc.ExercisesObj.WarrantPrefAggList)
            {
                Exercise e = kvp.Value;

                string key = wiCalc.ExercisesObj.BuildFromPriceKey(e);

                if (!SharesAgg.ContainsKey(key))
                {
                    double conv = 1;
                    double asIf = (double)e.Shares;

                    if (wiCalc.Outcomes.ContainsKey((e.ConvertsInto).ToString()))
                    {
                        conv = (double)wiCalc.Outcomes[(e.ConvertsInto).ToString()].ConvFactor;
                        asIf = asIf * conv;
                    }
                    SharesAgg.Add(key, new AggShareData((double)e.Shares, asIf, (e.ConvertsToCommon) ? commonID : e.ConvertsInto, SecurityMacTypes.Warrant, SecurityIssueTypes.Warrant, 0, "", 0, e.IsAPFApplied, e.VestTriggerMultiple > 1));

                    if (!PriceAgg.ContainsKey(key))
                        PriceAgg.Add(key, e.Price);
                }
            }
            #endregion ExercisesObj.WarrantPrefAggList

            #region ExercisesObj.DebtPrefAggList
            foreach (KeyValuePair<string, Exercise> kvp in wiCalc.ExercisesObj.DebtPrefAggList)
            {
                Exercise e = kvp.Value;

                string key = wiCalc.ExercisesObj.BuildFromPriceKey(e);

                if (!SharesAgg.ContainsKey(key))
                {
                    SharesAgg.Add(key, new AggShareData((double)e.ConShares, (double)e.ConShares, (e.ConvertsToCommon) ? commonID : e.ConvertsInto, SecurityMacTypes.ConDebt, SecurityIssueTypes.ConDebt, 0, "", 0, e.IsAPFApplied, false));

                    if (!PriceAgg.ContainsKey(key))
                        PriceAgg.Add(key, e.Price);
                }
            }
            #endregion

            #region wiCalc.ExercisesSARS
            foreach (KeyValuePair<decimal, Exercise> kvp in wiCalc.ExercisesSARS)
            {
                Exercise e = kvp.Value;

                string key = wiCalc.ExercisesObj.BuildFromPriceKey(e);

                if (!SharesAgg.ContainsKey(key))
                {
                    SharesAgg.Add(key, new AggShareData((double)e.Rights, (double)e.Rights, (e.ConvertsToCommon) ? commonID : e.ConvertsInto, SecurityMacTypes.StockAppreciationRight, SecurityIssueTypes.StockAppreciationRight, 0, "", 0, e.IsAPFApplied, false));

                    if (!PriceAgg.ContainsKey(key))
                        PriceAgg.Add(key, e.Price);
                }
            }
            #endregion wiCalc.ExercisesSARS

            #region wiCalc.ExercisesDebt
            foreach (KeyValuePair<decimal, Exercise> kvp in wiCalc.ExercisesDebt)
            {
                Exercise e = kvp.Value;

                string key = wiCalc.ExercisesObj.BuildFromPriceKey(e);

                if (!SharesAgg.ContainsKey(key))
                {
                    SharesAgg.Add(key, new AggShareData((double)e.ConShares, (double)e.ConShares, (e.ConvertsToCommon) ? commonID : e.ConvertsInto, SecurityMacTypes.ConDebt, SecurityIssueTypes.ConDebt, 0, "", 0, e.IsAPFApplied, false));

                    if (!PriceAgg.ContainsKey(key))
                        PriceAgg.Add(key, e.Price);
                }
            }
            #endregion wiCalc.ExercisesDebt

            // Non convertible debt
            #region wiCalc.AdjustmentsObj.DebtDetail
            foreach (KeyValuePair<string, DebtDetail> kvp in wiCalc.AdjustmentsObj.DebtDetail)
            {
                string key = kvp.Value.SeriesID.ToString();

                if (kvp.Value.SecIssueType == SecurityIssueTypes.Debt)
                {
                    if (!SharesAgg.ContainsKey(key))
                    {
                        SharesAgg.Add(key, new AggShareData((double)kvp.Value.Principal, (double)kvp.Value.Principal, "", SecurityMacTypes.Debt, SecurityIssueTypes.Debt, (double)kvp.Value.OustandingDebtValue, "", (double)kvp.Value.Principal, false, false));
                        if (!PriceAgg.ContainsKey(key))
                            PriceAgg.Add(key, 1);
                    }
                    else
                    {
                        SharesAgg[key].DebtPrin += (double)kvp.Value.Principal;
                        SharesAgg[key].OustandingDebt += (double)kvp.Value.OustandingDebtValue;
                        SharesAgg[key].AsIfShares += (double)kvp.Value.Principal;
                        SharesAgg[key].Shares += (double)kvp.Value.Principal;
                    }
                }
            }
            #endregion wiCalc.AdjustmentsObj.DebtDetail
        }

        private List<SecurityDebugData> _debugData;
        private class SecurityDebugData
        {
            public string typeName { get; set; }
            public string seriesId { get; set; }
            public string seriesName { get; set; }
            public decimal? price { get; set; }
            public SecurityIssueTypes issueType { get; set; }
            public override string ToString()
            {
                var p = price.HasValue ? price.ToString() : "null";
                return string.Format("Source: {0}; {1}-{2}; Price: {3}; Type: {4}", typeName, seriesId, seriesName, p, issueType);
            }
        }

    }
}
