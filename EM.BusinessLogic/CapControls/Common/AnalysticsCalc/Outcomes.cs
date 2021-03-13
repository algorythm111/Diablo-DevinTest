using System;
using System.Data;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Enum;
using EM.BusinessLogic.CapControls.ClientData;
using EM.BusinessLogic.CapControls.Schedules;
using NewRelic.Api.Agent;
using EM.BusinessLogic.CapControls.DataProcedures;
using System.Linq;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable]
    public class Outcomes
    {
        int clientID;
        DateTime closeDate;
        public Dictionary<string, Outcome> OutcomeList { get; set; }
        public Dictionary<string, Outcome> SeriesList { get; set; }
        public Dictionary<string, Outcome> SeriesChoiceList { get; set; }
        public Dictionary<string, Outcome> WarrantBaseList { get; set; }
        public Dictionary<string, Outcome> ConBaseList { get; set; }
        public Dictionary<string, Outcome> WarrantOutcomeList { get; set; }
        public Dictionary<string, Outcome> ConOutcomeList { get; set; }
        public Dictionary<string, Outcome> SeriesOutcomeList
        {
            get
            {
                return SeriesList;
            }
        }

        public List<Outcome> POCommon { get; set; }
        public List<Outcome> PORestricted { get; set; }

        public decimal TotalLPDividend { get; set; }
        public decimal TotalLPBasePreference { get; set; }
        public decimal TotalLPTotal { get; set; }
        public decimal TotalPayoutAmount { get; set; }
        public decimal TotalRedDividend { get; set; }
        public decimal TotalRedBasePreference { get; set; }
        public decimal TotalRedTotal { get; set; }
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
        public int PrefCount
        {
            get
            {
                return GetPrefCount();
            }
        }
        public bool HasCap { get; set; }
        public bool HasRestricted { get; set; }
        public bool HasStockDiv { get; set; }
        public string CommonSeriesID { get; set; }
        public int CapTableVersionId { get; set; }
        public string CommonSeriesName { get; set; }
        public decimal CommonCostBasis { get; set; }
        public AllClientData ClientData { get; set; }

        private static string GetNumbers(string input)
        {
            return new string(input.Where(c => char.IsDigit(c)).ToArray());
        }

        public Outcomes()
        {
            HasCap = false;
            HasStockDiv = false;
        }
        public Outcomes(int curClientID, DateTime curCloseDate, SortedList<decimal, decimal> deltaList, Exercises exObj, DataTable outDT, DataTable warDT, DataTable conDT, int capTableVersionId, AllClientData clientData)
        {
            clientID = curClientID;
            closeDate = curCloseDate;
            ClientData = clientData;
            CapTableVersionId = capTableVersionId;
            HasCap = false;
            HasStockDiv = false;
            LoadOutcomes(deltaList, exObj, outDT, warDT, conDT);
        }

        [Trace]
        private void LoadOutcomes(SortedList<decimal, decimal> deltaList, Exercises exObj, DataTable outDT, DataTable warDT, DataTable conDT)
        {
            LoadBaseOutcomes(outDT);
            LoadWarPref(deltaList, warDT);
            LoadConPref(deltaList, exObj, conDT);
            AggregateLevels(exObj);
        }

        [Trace]
        private CapControls.Schedules.ScheduleList GetSL(Dictionary<string, CapControls.Schedules.ScheduleList> sls, string secID)
        {
            if (!sls.ContainsKey(secID))
            {
                ScheduleList sl = new ScheduleList();
                sl.Load(clientID, secID, CapTableVersionId, ClientData);
                sls.Add(secID, sl);
            }

            return sls[secID];
        }

        [Trace]
        private void LoadBaseOutcomes(DataTable outDT)
        {
            Dictionary<string, CapControls.Schedules.ScheduleList> sls = new Dictionary<string, Schedules.ScheduleList>();

            //DataTable dt = da.ReturnRecordset("spGetCascadeOutcomeBaseData", paramList);
            DataTable dt = outDT;

            OutcomeList = new Dictionary<string, Outcome>();
            SeriesList = new Dictionary<string, Outcome>();

            foreach (DataRow row in dt.Rows)
            {
                short curSeniority = (row["seniority"] == DBNull.Value) ? (short)0 : Convert.ToInt16(row["seniority"]);

                if ((bool)row["isRestricted"])
                    HasRestricted = true;

                Outcome o = new Outcome();

                o.SeriesName = row["securitySeriesName"].ToString();
                o.LpDividends = (decimal)row["LiquidationDividend"];

                // Calculate the dividend based on div principal
                decimal liqDivPrin = (decimal)row["LiquidationDividendPrin"];
                decimal LiqDividends = 0;

                if (row["DivCalcTypeID"] != DBNull.Value)
                {
                    LiqDividends = DebtsDividends.CalculateDivsOverTime(closeDate, clientID, (DebtCalcType)Convert.ToByte(row["DivCalcTypeID"]),
                        row["securitySeriesID"].ToString(), Convert.ToDateTime(row["divStartDate"]), liqDivPrin, (DebtFreqency)Convert.ToByte(row["CalcFrequency"]),
                        (DebtPaymentType)Convert.ToByte(row["DivPaymentTypeID"]), (DebtDaysYears)Convert.ToByte(row["daysInYear"]), GetSL(sls, row["securitySeriesID"].ToString()),
                        CapTableVersionId);
                    o.LpDividends = LiqDividends;
                }

                o.LpBasePreference = (decimal)row["BaseLiquidation"];
                o.CcpCommonShares = (decimal)row["numberOfPreferred"];
                o.CcpDividends = (decimal)row["ConvertedDividend"];
                o.RedeemableShares = row["RedeemableShares"] == DBNull.Value ? 0 : (decimal)row["RedeemableShares"];

                // Calculate the dividend based on div principal
                decimal convDivPrin = (decimal)row["ConvertedDividendPrin"];
                decimal CcpDividends = 0;

                if (row["DivCalcTypeID"] != DBNull.Value)
                {
                    CcpDividends = DebtsDividends.CalculateDivsOverTime(closeDate, clientID, (DebtCalcType)Convert.ToByte(row["DivCalcTypeID"]),
                        row["securitySeriesID"].ToString(), Convert.ToDateTime(row["divStartDate"]), convDivPrin, (DebtFreqency)Convert.ToByte(row["CalcFrequency"]),
                        (DebtPaymentType)Convert.ToByte(row["DivPaymentTypeID"]), (DebtDaysYears)Convert.ToByte(row["daysInYear"]), GetSL(sls, row["securitySeriesID"].ToString()),
                        CapTableVersionId);
                    o.CcpDividends = CcpDividends;
                }

                o.CcpBasePreference = (decimal)row["ConvertedLiquidation"];
                o.Restricted = (decimal)row["numberOfRestricted"];
                o.Common = (decimal)row["numberOfCommon"];
                o.IssueID = row["issueID"].ToString();
                o.InvestorID = (int)row["investorID"];
                o.SeriesID = row["securitySeriesID"].ToString();
                o.IssueName = row["IssueName"].ToString();
                o.InvestorName = row["InvestorName"].ToString();
                o.RedemptionDividend = (decimal)row["RedemptionDividend"];


                // Calculate the dividend based on div principal
                decimal redDivPrin = (decimal)row["RedemptionDividendPrin"];
                decimal redDividends = 0;

                if (row["DivCalcTypeID"] != DBNull.Value)
                {
                    redDividends = DebtsDividends.CalculateDivsOverTime(closeDate, clientID, (DebtCalcType)Convert.ToByte(row["DivCalcTypeID"]),
                        row["securitySeriesID"].ToString(), Convert.ToDateTime(row["divStartDate"]), redDivPrin, (DebtFreqency)Convert.ToByte(row["CalcFrequency"]),
                        (DebtPaymentType)Convert.ToByte(row["DivPaymentTypeID"]), (DebtDaysYears)Convert.ToByte(row["daysInYear"]), GetSL(sls, row["securitySeriesID"].ToString()),
                        CapTableVersionId);
                    o.RedemptionDividend = redDividends;
                }

                o.RedemptionBasePreference = (decimal)row["RedemptionLiquidation"];
                o.IsPrefered = (bool)row["isPreferred"];
                o.Seniority = curSeniority;
                o.IsParticipating = (bool)row["isParticipating"];
                o.PercentCap = (decimal?)((row["percentCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["percentCap"]);
                o.FixedCap = (decimal?)((row["fixedCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["fixedCap"]);
                o.SeriesCap = (decimal?)((row["seriesCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["seriesCap"]);
                o.IncludeDivCap = (bool?)((row["includeDivCap"] == DBNull.Value) ? (bool?)null : (bool)row["includeDivCap"]);
                o.FromID = null;
                o.FromPrice = null;
                o.StockDivPaysIn = (bool?)((row["paysInID"] == DBNull.Value) ? (bool?)null : Convert.ToBoolean(row["paysInID"]));
                o.StockDivPaymentType = (decimal?)((row["stockPaymentType"] == DBNull.Value) ? (decimal?)null : (decimal)row["stockPaymentType"]);
                o.Delta = null;
                o.BasePrefPrice = null;
                o.FromType = null;
                o.IssueDate = Convert.ToDateTime(row["originalIssueDate"]);
                o.IssueType = (SecurityIssueTypes)Convert.ToByte(row["securityIssueTypeID"]);
                o.CostBasis = row["costBasis"] != DBNull.Value ? Convert.ToDecimal(row["costBasis"]) : 0;
                o.ID = row["clientProvidedID"].ToString();
                o.PricePerUnit = (row["pricePerUnit"] == DBNull.Value) ? 0 : Convert.ToDecimal(row["pricePerUnit"]);
                o.IsRedeemable = Convert.ToBoolean(row["isRedeemableOnly"]);
                o.ConvFactor = Convert.ToDecimal(row["ConvFactor"]);

                if (o.IssueType == SecurityIssueTypes.Common || o.IssueType == SecurityIssueTypes.CommonUnits)
                {
                    CommonSeriesID = o.SeriesID;
                    CommonSeriesName = o.SeriesName;
                    CommonCostBasis += o.CostBasis;
                }

                o.SetupOutcome();

                OutcomeList.Add(o.IssueID, o);

                if (curSeniority > MaxSeniority)
                    MaxSeniority = curSeniority;

                // Check for stock Div
                if (row["paysInID"] != DBNull.Value)
                    if (Convert.ToBoolean(row["paysInID"]) != false)
                        if (row["stockPaymentType"] != DBNull.Value)
                            HasStockDiv = true;
            }
        }

        [Trace]
        private string BuildDeltaKey(Outcome o)
        {
            return o.Delta.ToString() + "|" + o.IssueDate.ToString();
        }

        [Trace]
        private string BuildKey(Outcome o)
        {
            return o.IssueID.ToString() + "|" + o.IssueDate.ToString();
        }

        [Transaction]
        public string BuildSeriesKey(Outcome o)
        {
            return o.SeriesID.ToString() + "|" + o.IssueDate.ToShortDateString();
        }

        [Transaction]
        public string BuildConvertsKey(Outcome o)
        {
            string key = "";

            //            if (CalcLevel == CalcLevels.Series)
            key = o.SeriesID.ToString() + "|" + o.FromPrice.ToString();
            //            else
            //                key = o.SeriesID.ToString() + "|" + o.FromPrice.ToString () + "|" + o.IssueDate.ToString();

            return key;
        }

        [Transaction]
        public string BuildNewSeriesKey(string secID, string keyAdd)
        {
            return secID.ToString() + "|" + keyAdd + "|" + DateTime.Now.ToShortDateString();
        }

        [Transaction]
        public string BuildKeyWD(Outcome o)
        {
            string key = "";

            //            if (CalcLevel == CalcLevels.Series)
            key = o.SeriesID.ToString() + "|" + o.FromPrice.ToString();
            //            else
            //                key = o.SeriesID.ToString() + "|" + o.FromPrice.ToString () + "|" + o.IssueDate.ToString ();

            return key;
        }

        [Transaction]
        public int ParseKeySecID(string key)
        {
            string[] keys = key.Split('|');

            return Convert.ToInt32(GetNumbers(keys[0]));
        }

        [Trace]
        private void LoadWarPref(SortedList<decimal, decimal> deltaList, DataTable warDT)
        {
            ////DataTable dt = da.ReturnRecordset("spGetCascadeOutcomeConvertWarrant", paramList);
            DataTable dt = warDT;
            WarrantBaseList = new Dictionary<string, Outcome>();
            WarrantOutcomeList = new Dictionary<string, Outcome>();

            foreach (DataRow row in dt.Rows)
            {
                short curSeniority = (row["seniority"] == DBNull.Value) ? (short)0 : Convert.ToInt16(row["seniority"]);

                Outcome o = new Outcome();

                o.SeriesName = row["securitySeriesName"].ToString() + " " + String.Format("{0:c}", (decimal)row["exercisePrice"]) + " Warrants";
                o.LpDividends = (decimal)row["LiquidationDividend"];
                o.LpBasePreference = (decimal)row["BaseLiquidation"];
                o.CcpCommonShares = (decimal)row["numberOfPreferred"];
                o.CcpDividends = (decimal)row["ConvertedDividend"];
                o.CcpBasePreference = (decimal)row["ConvertedLiquidation"];
                o.Restricted = (decimal)row["numberOfRestricted"];
                o.Common = (decimal)row["numberOfCommon"];
                o.IssueID = row["issueID"].ToString();
                o.InvestorID = (int)row["investorID"];
                o.OrgSeriesID = o.SeriesID = row["PreferredSeriesID"].ToString();
                o.IssueName = "";
                o.InvestorName = row["InvestorName"].ToString();
                o.RedemptionDividend = (decimal)row["RedemptionDividend"];
                o.RedemptionBasePreference = (decimal)row["RedemptionLiquidation"];
                o.IsPrefered = (bool)row["isPreferred"];
                o.Seniority = curSeniority;
                o.IsParticipating = (bool)row["isParticipating"];
                o.PercentCap = (decimal?)((row["percentCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["percentCap"]);
                o.FixedCap = (decimal?)((row["fixedCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["fixedCap"]);
                o.SeriesCap = (decimal?)((row["seriesCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["seriesCap"]);
                o.IncludeDivCap = (bool?)((row["includeDivCap"] == DBNull.Value) ? (bool?)null : (bool)row["includeDivCap"]);
                o.FromID = row["WarrantSeriesID"].ToString();
                o.FromPrice = (decimal)row["exercisePrice"];
                o.StockDivPaysIn = (bool?)((row["paysInID"] == DBNull.Value) ? (bool?)null : Convert.ToBoolean(row["paysInID"]));
                o.StockDivPaymentType = (decimal?)((row["stockPaymentType"] == DBNull.Value) ? (decimal?)null : (decimal)row["stockPaymentType"]);
                o.Delta = (decimal?)((row["WarDelta"] == DBNull.Value) ? (decimal?)null : (decimal)row["WarDelta"]);
                o.BasePrefPrice = (decimal?)((row["BasePrefPrice"] == DBNull.Value) ? (decimal?)null : (decimal)row["BasePrefPrice"]);
                o.FromType = SecurityIssueTypes.Warrant;
                o.IssueDate = Convert.ToDateTime(row["originalIssueDate"]);
                o.IsRedeemable = Convert.ToBoolean(row["IsRedeemableOnly"]);
                o.IssueType = (SecurityIssueTypes)Convert.ToByte(row["SeriesIssueType"]);
                //                o.CostBasis = row["costBasis"] != DBNull.Value ? Convert.ToDecimal(row["costBasis"]) : 0;
                o.ConvFactor = Convert.ToDecimal(row["ConvFactor"]);
                o.PricePerUnit = Convert.ToDecimal(row["pricePerUnit"]);

                o.SetupOutcome();

                WarrantBaseList.Add(BuildKey(o), o);

                if (!deltaList.ContainsKey((decimal)o.Delta))
                {
                    deltaList.Add((decimal)o.Delta, (decimal)o.Delta);
                }
            }
        }

        [Trace]
        private void LoadConPref(SortedList<decimal, decimal> deltaList, Exercises exObj, DataTable conDT)
        {
            //DataTable dt = da.ReturnRecordset("spGetCascadeOutcomeConvertDebt", paramList);
            DataTable dt = conDT;

            ConBaseList = new Dictionary<string, Outcome>();
            ConOutcomeList = new Dictionary<string, Outcome>();

            foreach (DataRow row in dt.Rows)
            {
                short curSeniority = (row["seniority"] == DBNull.Value) ? (short)0 : Convert.ToInt16(row["seniority"]);
                decimal shares = 0;
                if (exObj.BaseList.ContainsKey(row["issueID"].ToString()))
                    shares = exObj.BaseList[row["issueID"].ToString()].ConShares;

                Outcome o = new Outcome();

                o.SeriesName = row["securitySeriesName"].ToString() + " " + String.Format("{0:c}", (decimal)row["exercisePrice"]);
                o.LpDividends = (decimal)row["LiquidationDividend"];
                o.LpBasePreference = (decimal)row["BaseLiquidation"] * shares;
                o.CcpCommonShares = (decimal)row["numberOfPreferred"] * shares;
                o.CcpDividends = (decimal)row["ConvertedDividend"];
                o.CcpBasePreference = (decimal)row["ConvertedLiquidation"] * shares;
                o.Restricted = (decimal)row["numberOfRestricted"];
                o.Common = (decimal)row["numberOfCommon"];
                o.IssueID = row["issueID"].ToString();
                o.InvestorID = (int)row["investorID"];
                o.SeriesID = row["PreferredSeriesID"].ToString();
                o.IssueName = "";
                o.InvestorName = row["InvestorName"].ToString();
                o.RedemptionDividend = (decimal)row["RedemptionDividend"];
                o.RedemptionBasePreference = (decimal)row["RedemptionLiquidation"] * shares;
                o.IsPrefered = (bool)row["isPreferred"];
                o.Seniority = curSeniority;
                o.IsParticipating = (bool)row["isParticipating"];
                o.PercentCap = (decimal?)((row["percentCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["percentCap"]);
                o.FixedCap = (decimal?)((row["fixedCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["fixedCap"]);
                o.SeriesCap = (decimal?)((row["seriesCap"] == DBNull.Value) ? (decimal?)null : (decimal)row["seriesCap"]) * shares;
                o.IncludeDivCap = (bool?)((row["includeDivCap"] == DBNull.Value) ? (bool?)null : (bool)row["includeDivCap"]);
                o.FromID = row["DebtSeriesID"].ToString();
                o.FromPrice = (decimal)row["exercisePrice"];
                o.StockDivPaysIn = (bool?)((row["paysInID"] == DBNull.Value) ? (bool?)null : Convert.ToBoolean(row["paysInID"]));
                o.StockDivPaymentType = (decimal?)((row["stockPaymentType"] == DBNull.Value) ? (decimal?)null : (decimal)row["stockPaymentType"]);
                o.Delta = (decimal?)((row["ConDelta"] == DBNull.Value) ? (decimal?)null : (decimal)row["ConDelta"]);
                o.BasePrefPrice = (decimal?)((row["BasePrefPrice"] == DBNull.Value) ? (decimal?)null : (decimal)row["BasePrefPrice"]);
                o.FromType = SecurityIssueTypes.ConDebt;
                o.IssueDate = Convert.ToDateTime(row["originalIssueDate"]);
                o.IsRedeemable = Convert.ToBoolean(row["IsRedeemableOnly"]);
                o.IssueType = (SecurityIssueTypes)Convert.ToByte(row["SeriesIssueType"]);
                //                o.CostBasis = row["costBasis"] != DBNull.Value ? Convert.ToDecimal(row["costBasis"]) : 0;
                o.ConvFactor = Convert.ToDecimal(row["ConvFactor"]);
                o.PricePerUnit = Convert.ToDecimal(row["pricePerUnit"]);

                o.SetupOutcome();
                ConBaseList.Add(BuildKey(o), o);

                if (!deltaList.ContainsKey((decimal)o.Delta))
                {
                    deltaList.Add((decimal)o.Delta, (decimal)o.Delta);
                }
            }
        }

        [Transaction]
        public void ClearWarrantDebtPref()
        {
            List<string> remove = new List<string>();

            foreach (KeyValuePair<string, Outcome> v in SeriesOutcomeList)
            {
                if (v.Value.FromID != null)
                {
                    remove.Add(v.Key);
                }
            }

            //foreach (KeyValuePair<string, Outcome> kv in WarrantBaseList)
            //{
            //    kv.Value.SeriesID = kv.Value.OrgSeriesID;
            //}

            foreach (string i in remove)
            {
                SeriesOutcomeList.Remove(i);
            }

            ResetOutcomesList();
        }

        [Trace]
        private void AggregateLevels(Exercises exObj)
        {
            foreach (KeyValuePair<string, Outcome> v in OutcomeList)
            {
                Outcome o = v.Value;

                if ((o.FixedCap != null) || (o.PercentCap != null))
                    HasCap = true;

                // Add to series list
                string key = BuildSeriesKey(o);
                if (SeriesList.ContainsKey(key))
                {
                    Outcome ot = SeriesList[key];
                    ot.LpDividends += o.LpDividends;
                    ot.LpBasePreference += o.LpBasePreference;
                    ot.RedemptionDividend += o.RedemptionDividend;
                    ot.RedemptionBasePreference += o.RedemptionBasePreference;
                    ot.CcpCommonShares += o.CcpCommonShares;
                    ot.RedeemableShares += o.RedeemableShares;
                    ot.CcpDividends += o.CcpDividends;
                    ot.CcpBasePreference += o.CcpBasePreference;
                    ot.Restricted += o.Restricted;
                    ot.Common += o.Common;
                    ot.FixedCap += o.FixedCap;
                    ot.PercentCap += o.PercentCap;
                    ot.SeriesCap += o.SeriesCap;
                    ot.IssueType = o.IssueType;
                    ot.CostBasis += o.CostBasis;

                    // Count originals
                    ot.orgCcpBasePref += o.orgCcpBasePref;
                    ot.orgCcpDividend += o.orgCcpDividend;
                    ot.orgCcpProRata += o.orgCcpProRata;
                    ot.orgCcpShares += o.orgCcpShares;
                    ot.orgLpDividend += o.orgLpDividend;

                    ot.PricePerUnit = o.PricePerUnit;
                    ot.IssueCnt++;
                }
                else
                {
                    Outcome no = new Outcome();

                    no.SeriesName = o.SeriesName;
                    no.LpDividends = o.orgLpDividend;
                    no.RedeemableShares = o.RedeemableShares;
                    no.LpBasePreference = o.LpBasePreference;
                    no.CcpCommonShares = o.CcpCommonShares;
                    no.CcpDividends = o.CcpDividends;
                    no.CcpBasePreference = o.CcpBasePreference;
                    no.Restricted = o.Restricted;
                    no.Common = o.Common;
                    no.IssueID = "-1";
                    no.InvestorID = -1;
                    no.SeriesID = o.SeriesID;
                    no.IssueName = "";
                    no.InvestorName = "";
                    no.RedemptionDividend = o.RedemptionDividend;
                    no.RedemptionBasePreference = o.RedemptionBasePreference;
                    no.IsPrefered = o.IsPrefered;
                    no.Seniority = o.Seniority;
                    no.IsParticipating = o.IsParticipating;
                    no.PercentCap = o.PercentCap;
                    no.FixedCap = o.FixedCap;
                    no.SeriesCap = o.SeriesCap;
                    no.IncludeDivCap = o.IncludeDivCap;
                    no.FromID = null;
                    no.FromPrice = null;
                    no.StockDivPaysIn = o.StockDivPaysIn;
                    no.StockDivPaymentType = o.StockDivPaymentType;
                    no.Delta = o.Delta;
                    no.BasePrefPrice = o.BasePrefPrice;
                    no.FromType = o.FromType;
                    no.IssueDate = o.IssueDate;
                    no.IssueCnt++;
                    no.IsRedeemable = o.IsRedeemable;
                    no.IssueType = o.IssueType;
                    no.CostBasis = o.CostBasis;
                    no.PricePerUnit = o.PricePerUnit;
                    no.ConvFactor = o.ConvFactor;

                    no.SetupOutcome();

                    SeriesList.Add(key, no);
                }
            }

            // Aggregate warrants
            foreach (KeyValuePair<string, Outcome> v in WarrantBaseList)
            {
                Outcome o = v.Value;

                string key = BuildKeyWD(v.Value);

                // Add to investor list
                if (WarrantOutcomeList.ContainsKey(key))
                {
                    WarrantOutcomeList[key].LpDividends += o.LpDividends;
                    WarrantOutcomeList[key].LpBasePreference += o.LpBasePreference;
                    WarrantOutcomeList[key].RedemptionDividend += o.RedemptionDividend;
                    WarrantOutcomeList[key].RedemptionBasePreference += o.RedemptionBasePreference;
                    WarrantOutcomeList[key].CcpCommonShares += o.CcpCommonShares;
                    WarrantOutcomeList[key].RedeemableShares += o.RedeemableShares;
                    WarrantOutcomeList[key].CcpDividends += o.CcpDividends;
                    WarrantOutcomeList[key].CcpBasePreference += o.CcpBasePreference;
                    WarrantOutcomeList[key].Restricted += o.Restricted;
                    WarrantOutcomeList[key].Common += o.Common;
                    WarrantOutcomeList[key].FixedCap += o.FixedCap;
                    WarrantOutcomeList[key].PercentCap += o.PercentCap;
                    WarrantOutcomeList[key].SeriesCap += o.SeriesCap;

                    WarrantOutcomeList[key].orgCcpBasePref += o.orgCcpBasePref;
                    WarrantOutcomeList[key].orgCcpDividend += o.orgCcpDividend;
                    WarrantOutcomeList[key].orgCcpProRata += o.orgCcpProRata;
                    WarrantOutcomeList[key].orgCcpShares += o.orgCcpShares;
                    WarrantOutcomeList[key].orgLpDividend += o.orgLpDividend;
                    WarrantOutcomeList[key].PricePerUnit = o.PricePerUnit;

                    WarrantOutcomeList[key].IssueCnt++;
                }
                else
                {
                    string serName = "";
                    if (exObj.WarrantPrefAggList.ContainsKey(key))
                        serName = exObj.WarrantPrefAggList[key].ConvertsSeriesName + " " + String.Format("{0:N2}", o.FromPrice) + " Warrants";

                    Outcome no = new Outcome();
                    no.SeriesName = serName;
                    no.LpDividends = o.orgLpDividend;
                    no.LpBasePreference = o.LpBasePreference;
                    no.CcpCommonShares = o.CcpCommonShares;
                    no.RedeemableShares = o.RedeemableShares;
                    no.CcpDividends = o.CcpDividends;
                    no.CcpBasePreference = o.CcpBasePreference;
                    no.Restricted = o.Restricted;
                    no.Common = o.Common;
                    no.IssueID = "-1";
                    no.InvestorID = o.InvestorID;
                    no.SeriesID = o.SeriesID;
                    no.IssueName = "";
                    no.InvestorName = o.InvestorName;
                    no.RedemptionDividend = o.RedemptionDividend;
                    no.RedemptionBasePreference = o.RedemptionBasePreference;
                    no.IsPrefered = o.IsPrefered;
                    no.Seniority = o.Seniority;
                    no.IsParticipating = o.IsParticipating;
                    no.PercentCap = o.PercentCap;
                    no.FixedCap = o.FixedCap;
                    no.SeriesCap = o.SeriesCap;
                    no.IncludeDivCap = o.IncludeDivCap;
                    no.FromID = o.FromID;
                    no.FromPrice = o.FromPrice;
                    no.StockDivPaysIn = o.StockDivPaysIn;
                    no.StockDivPaymentType = o.StockDivPaymentType;
                    no.Delta = o.Delta;
                    no.BasePrefPrice = o.BasePrefPrice;
                    no.FromType = o.FromType;
                    no.IssueDate = o.IssueDate;
                    no.IssueCnt = 1;
                    no.IsRedeemable = o.IsRedeemable;
                    no.PricePerUnit = o.PricePerUnit;
                    no.IssueType = o.IssueType;
                    no.ConvFactor = o.ConvFactor;

                    no.SetupOutcome();

                    WarrantOutcomeList.Add(key, no);
                    /*
                    WarrantOutcomeList.Add(key, new Outcome(serName, o.orgLpDividend, o.LpBasePreference,
                                                            o.CcpCommonShares, o.CcpDividends, o.CcpBasePreference,
                                                            o.Restricted, o.Common, -1, o.InvestorID,
                                                            o.SeriesID, "", o.InvestorName,
                                                            o.RedemptionDividend, o.RedemptionBasePreference,
                                                            o.IsPrefered, o.Seniority, o.IsParticipating,
                                                            o.PercentCap, o.FixedCap, o.SeriesCap, o.IncludeDivCap, o.FromID,
                                                            o.FromPrice, o.StockDivPaysIn, o.StockDivPaymentType, o.Delta, o.BasePrefPrice, o.FromType, o.IssueDate, 1, o.IsRedeemable));*/
                }
            }

            // Aggregate convertible debt
            foreach (KeyValuePair<string, Outcome> v in ConBaseList)
            {
                Outcome o = v.Value;

                string key = BuildKeyWD(v.Value);

                // Add to investor list
                if (ConOutcomeList.ContainsKey(key))
                {
                    ConOutcomeList[key].LpDividends += o.LpDividends;
                    ConOutcomeList[key].LpBasePreference += o.LpBasePreference;
                    ConOutcomeList[key].RedemptionDividend += o.RedemptionDividend;
                    ConOutcomeList[key].RedemptionBasePreference += o.RedemptionBasePreference;
                    ConOutcomeList[key].CcpCommonShares += o.CcpCommonShares;
                    ConOutcomeList[key].RedeemableShares += o.RedeemableShares;
                    ConOutcomeList[key].CcpDividends += o.CcpDividends;
                    ConOutcomeList[key].CcpBasePreference += o.CcpBasePreference;
                    ConOutcomeList[key].Restricted += o.Restricted;
                    ConOutcomeList[key].Common += o.Common;
                    ConOutcomeList[key].FixedCap += o.FixedCap;
                    ConOutcomeList[key].PercentCap += o.PercentCap;
                    ConOutcomeList[key].SeriesCap += o.SeriesCap;

                    ConOutcomeList[key].orgCcpBasePref += o.orgCcpBasePref;
                    ConOutcomeList[key].orgCcpDividend += o.orgCcpDividend;
                    ConOutcomeList[key].orgCcpProRata += o.orgCcpProRata;
                    ConOutcomeList[key].orgCcpShares += o.orgCcpShares;
                    ConOutcomeList[key].orgLpDividend += o.orgLpDividend;
                    ConOutcomeList[key].PricePerUnit = o.PricePerUnit;

                    ConOutcomeList[key].IssueCnt++;
                }
                else
                {
                    if (exObj.DebtPrefAggList.ContainsKey(key))
                    {
                        string serName = exObj.DebtPrefAggList[key].ConvertsSeriesName + " " + String.Format("{0:N2}", o.FromPrice) + " Convertible Debt";

                        Outcome no = new Outcome();
                        no.SeriesName = serName;
                        no.LpDividends = o.orgLpDividend;
                        no.LpBasePreference = o.LpBasePreference;
                        no.CcpCommonShares = o.CcpCommonShares;
                        no.RedeemableShares = o.RedeemableShares;
                        no.CcpDividends = o.CcpDividends;
                        no.CcpBasePreference = o.CcpBasePreference;
                        no.Restricted = o.Restricted;
                        no.Common = o.Common;
                        no.IssueID = "-1";
                        no.InvestorID = o.InvestorID;
                        no.SeriesID = o.SeriesID;
                        no.IssueName = "";
                        no.InvestorName = o.InvestorName;
                        no.RedemptionDividend = o.RedemptionDividend;
                        no.RedemptionBasePreference = o.RedemptionBasePreference;
                        no.IsPrefered = o.IsPrefered;
                        no.Seniority = o.Seniority;
                        no.IsParticipating = o.IsParticipating;
                        no.PercentCap = o.PercentCap;
                        no.FixedCap = o.FixedCap;
                        no.SeriesCap = o.SeriesCap;
                        no.IncludeDivCap = o.IncludeDivCap;
                        no.FromID = o.FromID;
                        no.FromPrice = o.FromPrice;
                        no.StockDivPaysIn = o.StockDivPaysIn;
                        no.StockDivPaymentType = o.StockDivPaymentType;
                        no.Delta = o.Delta;
                        no.BasePrefPrice = o.BasePrefPrice;
                        no.FromType = o.FromType;
                        no.IssueDate = o.IssueDate;
                        no.IssueCnt = 1;
                        no.IsRedeemable = o.IsRedeemable;
                        no.PricePerUnit = o.PricePerUnit;
                        no.IssueType = o.IssueType;
                        no.ConvFactor = o.ConvFactor;

                        no.SetupOutcome();

                        ConOutcomeList.Add(key, no);
                    }
                }
            }
        }

        [Transaction]
        public bool CalulateOutcomeTotals(decimal curPricePerCommonShare)
        {
            TotalLPBasePreference = 0;
            TotalLPDividend = 0;
            TotalLPTotal = 0;
            TotalPayoutAmount = 0;
            TotalCCPDividend = 0;
            TotalCCPBasePreference = 0;
            TotalCCPShares = 0;
            TotalOptCommonShares = 0;
            TotalOptTotal = 0;
            TotalSeriesCap = 0;
            TotalDividendPreferencePayout = 0;
            TotalCommon = 0;
            TotalRestricted = 0;
            TotalRedBasePreference = 0;
            TotalRedDividend = 0;
            TotalRedTotal = 0;
            TotalCCPProrata = 0;
            TotalCCPTotal = 0;
            TotalStockDivPIK = 0;

            bool LiquidationCommon = false;

            foreach (KeyValuePair<string, Outcome> o in SeriesList)
                if (CalcSingleOutcome(o.Value, curPricePerCommonShare))
                    LiquidationCommon = true;
            return LiquidationCommon;
        }

        [Transaction]
        public bool CalcSingleOutcome(Outcome o, decimal curPricePerCommonShare)
        {
            bool liqCommon = false;

            o.PriceCommonShare = curPricePerCommonShare;
            o.CalculateTotals(true);

            TotalCCPBasePreference += o.CcpBasePreference;
            TotalCCPDividend += o.CcpDividends;

            //			System.Diagnostics.Debug.WriteLine(o.IssueID.ToString() + " " + o.CcpDividends.ToString());

            TotalCCPShares += o.CcpCommonShares;
            TotalCCPProrata += o.CcpCommonProrata;
            TotalCCPTotal += o.CcpTotal;

            TotalOptCommonShares += o.OptCommonShares;
            TotalOptTotal += o.OptTotal;

            if (o.SeriesCap != null)
                TotalSeriesCap += (decimal)o.SeriesCap;

            TotalDividendPreferencePayout += o.OptDividendPreference;

            TotalCommon += o.Common;
            TotalRestricted += o.Restricted;

            TotalLPBasePreference += o.LpBasePreference;
            TotalLPDividend += o.LpDividends;
            TotalLPTotal += o.LpTotal;

            TotalStockDivPIK += o.StockDivPIK;

            TotalRedBasePreference += o.RedemptionBasePreference;
            TotalRedDividend += o.RedemptionDividend;
            TotalRedTotal += o.RedemptionTotal;

            if (o.RedemptionTotal > o.LpTotal)
            {
                if (o.CcpTotal > o.RedemptionTotal)
                {
                    TotalPayoutAmount += o.CcpTotal;
                    liqCommon = true;
                }
                else
                    TotalPayoutAmount += o.RedemptionTotal;
            }
            else
            {
                if (o.CcpTotal > o.LpTotal)
                {
                    TotalPayoutAmount += o.CcpTotal;
                    liqCommon = true;
                }
                else
                    TotalPayoutAmount += o.LpTotal;
            }

            //            TotalPayoutAmount += (o.RedemptionTotal > o.LpTotal) ? o.RedemptionTotal : o.LpTotal;
            return liqCommon;
        }

        [Transaction]
        public bool AdjustBasePrefs()
        {
            TotalCCPBasePreference = 0;
            TotalCCPTotal = 0;
            bool adjust = false;

            foreach (KeyValuePair<string, Outcome> o in SeriesList)
                if (AdjustBasePref(o.Value))
                    adjust = true;
            return adjust;
        }

        [Transaction]
        public void AdjustCommonShares()
        {
            TotalCCPTotal = 0;

            foreach (KeyValuePair<string, Outcome> o in SeriesList)
                AdjustCommonShares(o.Value);
        }

        [Transaction]
        public void ResetValues()
        {
            foreach (KeyValuePair<string, Outcome> o in SeriesList)
                o.Value.ResetValues();
        }

        [Trace]
        private bool AdjustBasePref(Outcome o)
        {
            bool adjust = false;
            if ((o.SeriesCapChoice == CapChoice.ConvertPlusDiv) || (o.SeriesCapChoice == CapChoice.Convert))
            {
                o.CcpTotal -= o.CcpBasePreference;
                o.CcpBasePreference = 0;
                adjust = true;
            }

            /*            if ((o.SeriesCapChoice == CapChoice.CappedTotal) ||
                            (o.SeriesCapChoice == CapChoice.CapDividend))
                        {
                            o.CcpCommonShares = 0;
                            adjust = true;
                        }*/
            TotalCCPBasePreference += o.CcpBasePreference;
            //            TotalCCPTotal += o.CcpTotal;

            return adjust;
        }

        [Trace]
        private void AdjustCommonShares(Outcome o)
        {
            if ((o.SeriesCapChoice == CapChoice.CappedTotal) ||
                (o.SeriesCapChoice == CapChoice.CapDividend))
            {
                o.CcpCommonShares = 0;
            }
            //            TotalCCPBasePreference += o.CcpBasePreference;
            TotalCCPTotal += o.CcpTotal;
        }

        [Transaction]
        public void ResetOutcomesList()
        {
            Dictionary<string, Outcome> ol = new Dictionary<string, Outcome>();

            foreach (KeyValuePair<string, Outcome> kv in SeriesList)
                ol.Add(kv.Key, kv.Value);

            SeriesList = new Dictionary<string, Outcome>();

            foreach (KeyValuePair<string, Outcome> kv in ol)
            {
                Outcome o = kv.Value;
                SeriesList.Add(kv.Key, kv.Value);
            }
        }
        public int GetPrefCount()
        {
            int cnt = 0;
            foreach (KeyValuePair<string, Outcome> v in SeriesChoiceList)
                if (v.Value.IsPrefered)
                    cnt++;
            return cnt;
        }

        [Transaction]
        public void AggregateByDecision(bool fromLiq, Dictionary<string, Guid> SeriesGuids)
        {
            SeriesChoiceList = new Dictionary<string, Outcome>();

            // Loop through each series list and aggregate down to series/decision
            foreach (KeyValuePair<string, Outcome> v in SeriesList)
            {
                Outcome o = v.Value;

                string key = "";

                if (o.FromID != null)
                {
                    key = o.FromID.ToString();

                    if (!fromLiq)
                        key += "|" + o.CalcChoice.ToString();
                }
                else
                {
                    key = o.SeriesID.ToString();
                    if (!fromLiq)
                        key += "|" + o.CalcChoice.ToString();
                }

                if (SeriesChoiceList.ContainsKey(key))
                {
                    Outcome agg = SeriesChoiceList[key];

                    if (o.CalcChoice == CalcChoice.Liquidation)
                        agg.CalcChoice = CalcChoice.Liquidation;

                    agg.orgCcpShares += o.orgCcpShares;
                    agg.CcpCommonProrata += o.CcpCommonProrata;
                    agg.CcpDividends += o.CcpDividends;
                    agg.CcpBasePreference += o.CcpBasePreference;
                    agg.CcpTotal += o.CcpTotal;
                    agg.CcpCommonShares += o.CcpCommonShares;
                    agg.RedeemableShares += o.RedeemableShares;
                    agg.IssueType = o.IssueType;

                    agg.Restricted += o.Restricted;

                    agg.LpDividends += o.LpDividends;
                    agg.LpBasePreference += o.LpBasePreference;
                    agg.LpTotal += o.LpTotal;

                    agg.RedemptionDividend += o.RedemptionDividend;
                    agg.RedemptionBasePreference += o.RedemptionBasePreference;
                    agg.RedemptionTotal += o.RedemptionTotal;

                    agg.OptCommonShares += o.OptCommonShares;
                    agg.OptDividendPreference += o.OptDividendPreference;
                    agg.OptDividend += o.OptDividend;
                    agg.OptTotal += o.OptTotal;
                    agg.SeriesCap += o.SeriesCap;

                    agg.PoDividend += o.PoDividend;
                    agg.PoPreference += o.PoPreference;
                    agg.PoTotal += o.PoTotal;
                    agg.CostBasis += o.CostBasis;
                    agg.PricePerUnit = o.PricePerUnit;

                    agg.IssueCnt += o.IssueCnt;

                    if (MaxSeniority < agg.Seniority)
                        MaxSeniority = agg.Seniority;
                }
                else
                {
                    Outcome agg = new Outcome();

                    int serKey = ParseKeySecID(v.Key);


                    agg.SeniorityDesc = o.SeniorityDesc;
                    agg.BasePrefPrice = o.BasePrefPrice;
                    agg.CalcChoice = o.CalcChoice;
                    agg.CcpBasePreference = o.CcpBasePreference;
                    agg.CcpCommonProrata = o.CcpCommonProrata;
                    agg.CcpCommonShares = o.CcpCommonShares;
                    agg.RedeemableShares = o.RedeemableShares;
                    agg.CcpDividends = o.CcpDividends;
                    agg.CcpTotal = o.CcpTotal;
                    agg.ClientID = o.ClientID;
                    agg.Color = o.Color;
                    agg.Common = o.Common;
                    agg.Delta = o.Delta;
                    agg.FixedCap = o.FixedCap;
                    agg.FromID = o.FromID;
                    agg.FromPrice = o.FromPrice;
                    agg.FromType = o.FromType;
                    agg.IncludeDivCap = o.IncludeDivCap;
                    agg.IncludeInLiq = o.IncludeInLiq;
                    agg.InvestorID = o.InvestorID;
                    agg.InvestorName = o.InvestorName;
                    agg.IsParticipating = o.IsParticipating;
                    agg.IsPrefered = o.IsPrefered;
                    agg.IssueDate = o.IssueDate;
                    agg.IssueID = o.IssueID;
                    agg.IssueName = o.IssueName;
                    agg.LiquidationDecision = o.LiquidationDecision;
                    agg.LpBasePreference = o.LpBasePreference;
                    agg.LpDividends = o.LpDividends;
                    agg.LpTotal = o.LpTotal;
                    agg.OptCommonShares = o.OptCommonShares;
                    agg.OptDividendPreference = o.OptDividendPreference;
                    agg.OptDividend = o.OptDividend;
                    agg.OptTotal = o.OptTotal;
                    agg.orgCcpBasePref = o.orgCcpBasePref;
                    agg.orgCcpDividend = o.orgCcpDividend;
                    agg.orgCcpProRata = o.orgCcpProRata;
                    agg.orgCcpShares = o.orgCcpShares;
                    agg.orgLpDividend = o.orgLpDividend;
                    agg.PercentCap = o.PercentCap;
                    agg.PoDividend = o.PoDividend;
                    agg.PoPercentage = o.PoPercentage;
                    agg.PoPreference = o.PoPreference;
                    agg.PoTotal = o.PoTotal;
                    agg.PriceCommonShare = o.PriceCommonShare;
                    agg.RedemptionBasePreference = o.RedemptionBasePreference;
                    agg.RedemptionDividend = o.RedemptionDividend;
                    agg.RedemptionTotal = o.RedemptionTotal;
                    agg.Restricted = o.Restricted;
                    agg.Seniority = o.Seniority;
                    agg.SeniorityDesc = o.SeniorityDesc;
                    agg.SeriesCap = o.SeriesCap;
                    agg.SeriesCapChoice = o.SeriesCapChoice;
                    agg.SeriesID = o.SeriesID;
                    agg.SeriesName = o.SeriesName;
                    agg.StockDivPaymentType = o.StockDivPaymentType;
                    agg.StockDivPaysIn = o.StockDivPaysIn;
                    agg.StockDivPIK = o.StockDivPIK;
                    //                    agg.UniqueID = o.UniqueID;
                    agg.IssueCnt = o.IssueCnt;
                    agg.IssueType = o.IssueType;

                    agg.CostBasis = o.CostBasis;
                    agg.PricePerUnit = o.PricePerUnit;
                    agg.IsRedeemable = o.IsRedeemable;
                    agg.ConvFactor = o.ConvFactor;

                    if (fromLiq)
                    {
                        if (SeriesGuids.ContainsKey(key))
                            agg.UniqueID = SeriesGuids[key];
                        else
                            SeriesGuids.Add(key, agg.UniqueID);
                    }
                    SeriesChoiceList.Add(key, agg);

                    if (MaxSeniority < agg.Seniority)
                        MaxSeniority = agg.Seniority;
                }
            }
        }

        [Transaction]
        public Outcome FindOutcome(string seriesKey)
        {
            Outcome o = null;

            if (SeriesChoiceList.ContainsKey(seriesKey) ||
                ConOutcomeList.ContainsKey(seriesKey) ||
                WarrantOutcomeList.ContainsKey(seriesKey))
            {
                if (SeriesChoiceList.ContainsKey(seriesKey))
                    o = SeriesChoiceList[seriesKey];
                else if (WarrantOutcomeList.ContainsKey(seriesKey))
                    o = WarrantOutcomeList[seriesKey];
                else if (ConOutcomeList.ContainsKey(seriesKey))
                    o = ConOutcomeList[seriesKey];
            }

            return o;
        }
    }
}


