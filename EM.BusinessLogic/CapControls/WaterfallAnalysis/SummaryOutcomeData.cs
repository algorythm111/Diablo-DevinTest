using EM.BusinessLogic.Analytics.CapTableAnalyticsCalc;
using EM.BusinessLogic.CapControls.Common;
using EM.BusinessLogic.CapControls.Enum;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls.WaterfallAnalysis
{
    public enum TAEVTypes
    {
        SecuritySeries,
        Investor
    }
    public class TAEVItem
    {
        public int ClientID { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public decimal? Shares { get; set; }
        public string Color { get; set; }
        public string CalcDesc { get; set; }
        public Guid UniqueID { get; set; }
        public string SeriesID { get; set; }
        public decimal TotalShares { get; set; }
        public decimal PPS { get; set; }
        public string FromID { get; set; }
        public decimal? PricePerUnit { get; set; }
        public decimal? Allocation { get; set; }
        public TAEVTypes Type { get; set; }
        public decimal InvCostBasis { get; set; } // Added to show investor return for WFA Chart
        public int? InvestorId { get; set; }

        public TAEVItem() : base()
        {
            Type = TAEVTypes.SecuritySeries;
        }
        public TAEVItem(int clientID, string desc, decimal amt, decimal? shares, string color, string calcDesc, Guid uniqueID,
            string seriesID, decimal totShares, decimal pps, string fromID, decimal? pricePerUnit = null, int? investorID = null, TAEVTypes type = TAEVTypes.SecuritySeries) : this()
        {
            UniqueID = uniqueID;
            ClientID = clientID;
            Description = desc;
            Amount = amt;
            Color = color;
            Shares = shares;
            CalcDesc = calcDesc;
            SeriesID = seriesID;
            TotalShares = totShares;
            PPS = pps;
            FromID = fromID;
            PricePerUnit = pricePerUnit;
            Type = type;
            InvestorId = investorID;
        }
    }
    public class SummaryOutcomeData
    {
        public CapTableAnalyticsCalcEngine wiCalc { get; set; }
        public List<TAEVItem> Outcomes { get; set; }
        public List<TAEVItem> TAEVDetail { get; set; }
        public List<TAEVItem> TOTDetail { get; set; }
        public List<TAEVItem> DebtDetail { get; set; }
        private Dictionary<string, decimal> Outstanding { get; set; }
        public bool hasPrefered { get; set; }
        public bool hasOption { get; set; }
        public bool hasWarrant { get; set; }
        public bool hasWarrantPref { get; set; }
        public bool hasDebtPref { get; set; }
        public bool hasNonDebt { get; set; }
        public bool hasSAR { get; set; }
        public bool hasCon { get; set; }
        public bool hasRestricted { get; set; }
        public bool hasCO { get; set; }

        //        public DataTable ConDT { get; set; }

        public SummaryOutcomeData()
        {
        }
        public SummaryOutcomeData(SummaryOutcomeParams prms)
        {
            // Build Required data tables
            GetData(prms);
        }
        private void GetData(SummaryOutcomeParams prms)
        {
            decimal totalPref = 0;
            decimal totalPrefShares = 0;

            // Run the wi calc
            wiCalc = null;
            wiCalc = new CapTableAnalyticsCalcEngine((int)prms.ClientID, (int)prms.ScenarioID);
            //wiCalc = new WICalc((int)prms.ClientID, (int)prms.ScenarioID);
            wiCalc.RunCalc((int)prms.ScenarioID);

            LoadOutstanding(prms);

            // Build preferred list
            short i = 0;

            if (wiCalc.Liquidation)
            {
                totalPref = GetLiqOutcomes(prms, ref i);
            }
            else
            {
                Outcomes = new List<TAEVItem>();
                foreach (KeyValuePair<string, Outcome> val in wiCalc.Outcomes)
                {
                    if (val.Value.IsPrefered)
                    {
                        // Client id is for the totals sum
                        totalPref += val.Value.OptTotal;
                        totalPrefShares += val.Value.OptCommonShares;

                        string serName = val.Value.SeriesDisplayName;
                        decimal ppu = 0;

                        decimal shares = 0;

                        string seriesID = val.Value.SeriesID;

                        if (val.Value.FromID != null)
                            if (val.Value.FromID != val.Value.SeriesID)
                                seriesID = val.Value.FromID;

                        if (Outstanding.ContainsKey(seriesID))
                        {
                            shares = Outstanding[seriesID];
                        }


                        //if (shares != 0)
                        //    ppu = val.Value.OptTotal / shares;

                        decimal amt = val.Value.OptTotal;

                        if (shares != 0)
                        {
                            ppu = (val.Value.OptTotal / (shares));

                            // Per Danny remove exercise price from FMV and total paid
                            if (val.Value.FromPrice != null)
                            {
                                bool debt = wiCalc.AdjustmentsObj.DebtAggPrefBySeries.ContainsKey(val.Value.FromID);

                                DebtDetail dd = null;

                                if (debt)
                                    dd = wiCalc.AdjustmentsObj.DebtAggPrefBySeries[val.Value.FromID];

                                if (debt)
                                    amt = val.Value.OptTotal - dd.Unconverted;
                                else
                                    amt = val.Value.OptTotal - ((((val.Value.OptCommonShares == 0) ? val.Value.orgCcpShares : val.Value.OptCommonShares) / val.Value.ConvFactor) * (decimal)val.Value.FromPrice);

                                if (debt)
                                    ppu = val.Value.OptTotal / dd.Unconverted;
                                else
                                    ppu = amt / (((val.Value.OptCommonShares == 0) ? val.Value.orgCcpShares : val.Value.OptCommonShares) / val.Value.ConvFactor);

                                if (amt < 0)
                                    amt = 0;
                            }
                        }

                        Outcomes.Add(new TAEVItem((int)prms.ClientID, serName, amt, val.Value.OptCommonShares, ReportHelper.NextColor(i, out i), val.Value.CalcChoiceText, Guid.NewGuid(), val.Value.SeriesID, 0, wiCalc.PricePerCommonShare, null, ppu));
                    }
                }
            }

            hasPrefered = (wiCalc.OutcomesObj.PrefCount != 0);
            hasOption = (wiCalc.ExercisesOptions.Count != 0);
            hasWarrant = (wiCalc.ExercisesWarrants.Count != 0);
            hasWarrantPref = (wiCalc.ExercisesObj.WarrantPrefAggList.Count != 0);
            hasDebtPref = (wiCalc.ExercisesObj.DebtPrefAggList.Count != 0);
            hasNonDebt = (wiCalc.AdjustmentsObj.DebtDetail.Count != 0);
            hasSAR = (wiCalc.ExercisesSARS.Count != 0);
            hasCon = (wiCalc.ExercisesDebt.Count != 0);
            hasRestricted = (wiCalc.OutcomesObj.HasRestricted);
            hasCO = (wiCalc.Scenario.CarveOuts.Count != 0);

            // Build TAEV List
            TAEVDetail = new List<TAEVItem>();
            TAEVDetail.Add(new TAEVItem((int)prms.ClientID, "Enterprise Value", wiCalc.EnterpriseValue, 0, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
            if (wiCalc.AdjustmentsObj.TotalPositiveAdjustments != 0)
                TAEVDetail.Add(new TAEVItem((int)prms.ClientID, "Positive Adjustments", wiCalc.AdjustmentsObj.TotalPositiveAdjustments, 0, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));

            if (wiCalc.AdjustmentsObj.TotalNegativeAdjustmentsNoDebt != 0)
                TAEVDetail.Add(new TAEVItem((int)prms.ClientID, "Negative Adjustments", wiCalc.AdjustmentsObj.TotalNegativeAdjustmentsNoDebt * -1, 0, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));

            if (hasNonDebt)
                TAEVDetail.Add(new TAEVItem((int)prms.ClientID, "Non-Convertible Debt", wiCalc.AdjustmentsObj.GetNonConDebtAmount() * -1, 0, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
            if (hasCon)
                TAEVDetail.Add(new TAEVItem((int)prms.ClientID, "Convertible Debt", wiCalc.ExercisesObj.TotalConDebtToPay * -1, 0, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));

            if (hasCO)
                TAEVDetail.Add(new TAEVItem((int)prms.ClientID, "Carve-Out Adjustments", wiCalc.Scenario.GetCarveoutTotalAmount() * -1, 0, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));

            // Build total dollars
            TOTDetail = new List<TAEVItem>();

            decimal totDollars = 0;

            if (!wiCalc.Liquidation)
            {
                TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Common (Before any conversions)", wiCalc.PricePerCommonShare * wiCalc.CommonShares, wiCalc.CommonShares, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += wiCalc.PricePerCommonShare * wiCalc.CommonShares;

                if (hasRestricted)
                {
                    TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Restricted Common", wiCalc.PricePerCommonShare * wiCalc.RestrictedCommon, wiCalc.RestrictedCommon, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                    totDollars += wiCalc.PricePerCommonShare * wiCalc.RestrictedCommon;
                }
            }

            if (hasOption)
            {
                TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Options", (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromOpt) - wiCalc.ExercisesObj.TotalProceedsFromOptInclude, wiCalc.ExercisesObj.TotalSharesFromOpt, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromOpt) - wiCalc.ExercisesObj.TotalProceedsFromOptInclude;
            }

            if (hasWarrant)
            {
                TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Warrants exercised into Common", (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromWar) - wiCalc.ExercisesObj.TotalProceedsFromWarInclude, wiCalc.ExercisesObj.TotalSharesFromWar, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromWar) - wiCalc.ExercisesObj.TotalProceedsFromWarInclude;
            }

            if (hasCon)
            {
                TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Convertible Debt (Converted into Common)", (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromCon), wiCalc.ExercisesObj.TotalSharesFromCon, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += (wiCalc.PricePerCommonShare * wiCalc.ExercisesObj.TotalSharesFromCon);
            }

            if (hasSAR)
            {
                TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Appreciation Rights", wiCalc.ExercisesObj.TotalSarsPayoutInclude, (decimal?)null, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += wiCalc.ExercisesObj.TotalSarsPayoutInclude;
            }

            // Non Con Dedbt
            //            TOTDetail.Add(new TAEVItem(prms.ClientID, "Non-Convertible Debt Balance", wiCalc.AdjustmentsObj.GetNonConDebtAmount(), (decimal?)null, ReportHelper.NextColor(i, out i), ""));

            //			if (!wiCalc.Liquidation)
            //			{
            if (Outcomes.Count > 0)
            {
                TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Proceeds from Preferred", totalPref, totalPrefShares, "", "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += totalPref;
            }
            //			}

            //if (hasWarrantPref)
            //{
            //    TOTDetail.Add(new TAEVItem((int)prms.ClientID, "Less proceeds from Preferred Warrants", wiCalc.ExercisesObj.TotalProceedsFromWarPrefInclude * -1, wiCalc.ExercisesObj.TotalSharesFromWarPref, "", "", Guid.NewGuid(), 0, 0, wiCalc.PricePerCommonShare, null));
            //    totDollars += wiCalc.ExercisesObj.TotalProceedsFromWarPrefInclude * -1;
            //}

            DebtDetail = new List<TAEVItem>();
            // Debt Detail
            if (hasNonDebt)
            {
                DebtDetail.Add(new TAEVItem((int)prms.ClientID, "Non-Convertible Debt", wiCalc.AdjustmentsObj.GetNonConDebtAmount(), 0, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += wiCalc.AdjustmentsObj.GetNonConDebtAmount();
            }
            if (hasCon)
            {
                DebtDetail.Add(new TAEVItem((int)prms.ClientID, "Convertible Debt (To be Paid in Cash)", wiCalc.ExercisesObj.TotalConDebtToPay, 0, ReportHelper.NextColor(i, out i), "", Guid.NewGuid(), "", 0, wiCalc.PricePerCommonShare, null));
                totDollars += wiCalc.ExercisesObj.TotalConDebtToPay;
            }

            foreach (TAEVItem ti in TOTDetail)
            {
                ti.Allocation = 0;

                if ((totDollars > 0))
                    ti.Allocation = ti.Amount / totDollars;
            }

            foreach (TAEVItem ti in DebtDetail)
            {
                ti.Allocation = 0;

                if (totDollars > 0)
                    ti.Allocation = ti.Amount / totDollars;
            }
        }
        private void LoadOutstanding(SummaryOutcomeParams prms)
        {
            DataAccess da = new DataAccess();

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", prms.ClientID);
            paramList.Add("@nScenarioID", prms.ScenarioID);
            //paramList.Add("@capTableVersionId", CapTableVersion.DefaultVersion);
            DataTable dt = da.ReturnRecordset("spGetSeriesOutstanding", paramList);

            Outstanding = new Dictionary<string, decimal>();

            foreach (DataRow row in dt.Rows)
            {
                Outstanding.Add(row["securitySeriesID"].ToString(), Convert.ToDecimal(row["outstanding"]));
            }

            // add convertible debt
            foreach (KeyValuePair<string, DebtDetail> kvp in wiCalc.AdjustmentsObj.DebtAggPrefBySeries)
            {
                Outstanding.Add(kvp.Key, kvp.Value.RemainShares);
            }


            //DataTable dt2 = da.ReturnRecordset("spGetSeriesDebtDetail", paramList);

            //dt = new DataTable ();

            //dt = SecuritySeriesInformation.AdjustSeriesDT(dt, true, (DateTime)wiCalc.CloseDate, dt2, prms.ClientID, false);

        }
        private decimal GetLiqOutcomes(SummaryOutcomeParams prms, ref short j)
        {
            Outcomes = new List<TAEVItem>();
            decimal totPref = 0;
            short iCol = j;

            for (int i = 1; i < wiCalc.OutcomesObj.MaxSeniority + 1; i++)
            {
                foreach (KeyValuePair<string, Outcome> v in wiCalc.Outcomes)
                {
                    Outcome o = v.Value;
                    decimal amt = 0;

                    decimal ppu = 0;

                    if ((o.IsPrefered) && (o.Seniority == i))
                    {
                        bool redemption = (o.RedemptionTotal >= o.LpTotal);

                        string desc;
                        if (o.LiquidationDecision == OptDecision.Liquidation)
                        {
                            desc = "Liquidation";
                        }
                        else if (o.LiquidationDecision == OptDecision.Redemption)
                        {
                            desc = "Redemption";
                        }
                        else if (o.LiquidationDecision == OptDecision.ProRata)
                        {
                            desc = "Allocated Pro-Rata";
                        }
                        else
                            desc = "Out of the Money";

                        ///prop-rata, redemption based ReadOnlyException shares = 0 if 0 use price per unit else formula
                        ///liquidation price per unit
                        ///out of money 0
                        ///


                        decimal shares = 0;

                        string seriesID = o.SeriesID;

                        if (o.FromID != null)
                            if (o.FromID != o.SeriesID)
                                seriesID = o.FromID;

                        if (Outstanding.ContainsKey(seriesID))
                        {
                            shares = Outstanding[seriesID];
                        }

                        amt = o.PoTotal;

                        if (shares != 0)
                        {
                            ppu = (o.PoTotal / shares);

                            // Per Danny remove exercise price from FMV and total paid
                            if (o.FromPrice != null)
                            {

                                bool debt = wiCalc.AdjustmentsObj.DebtAggPrefBySeries.ContainsKey(o.FromID);

                                DebtDetail dd = null;

                                if (debt)
                                    dd = wiCalc.AdjustmentsObj.DebtAggPrefBySeries[o.FromID];

                                if (debt)
                                    amt = o.PoTotal - dd.Unconverted;
                                else
                                    amt = o.PoTotal - (o.CcpCommonShares / o.ConvFactor) * (decimal)o.FromPrice;
                                //                                    amt = o.PoTotal - ((((o.OptCommonShares == 0) ? o.orgCcpShares : o.OptCommonShares) / o.ConvFactor) * (decimal)o.FromPrice);

                                if (debt)
                                    ppu = o.PoTotal / dd.Unconverted;
                                else
                                    ppu = amt / (o.CcpCommonShares / o.ConvFactor);
                                //                                ppu = amt / (((o.OptCommonShares == 0) ? val.Value.orgCcpShares : val.Value.OptCommonShares) / val.Value.ConvFactor);

                                if (amt < 0)
                                    amt = 0;
                            }
                        }

                        Outcomes.Add(new TAEVItem((int)prms.ClientID, o.SeriesDisplayName, amt, (redemption) ? o.RedemptionTotal : o.LpTotal, ReportHelper.NextColor(iCol, out iCol), desc, Guid.NewGuid(), o.SeriesID, 0, wiCalc.PricePerCommonShare, null, ppu));
                        totPref += amt;
                    }
                }
            }

            j = iCol;
            return totPref;
        }
        public DataTable GetScenarios(SummaryOutcomeParams prms, Guid userID)
        {
            DataAccess da = new DataAccess();

            Dictionary<string, object> paramList = new Dictionary<string, object>();
            paramList.Add("@nClientID", prms.ClientID);
            paramList.Add("@gUserID", userID);
            return da.ReturnRecordset("spGetClientOutcomeScenarios", paramList);
        }
    }
}
