using System;
using EM.BusinessLogic.CapControls.Enum;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable]
    public class Outcome
    {
        public int ClientID { get; set; }
        public string IssueID { get; set; }
        public int InvestorID { get; set; }
        public string SeriesID { get; set; }
        public string IssueName { get; set; }
        public string InvestorName { get; set; }
        public string SeriesName { get; set; }
        public string SeriesDisplayName
        {
            get
            {
                return SeriesName + "  (" + String.Format("{0:N0}", IssueCnt) + " issuances)";
            }
        }
        public string SeriesRangeName
        {
            get
            {
                return SeriesName + " (" + CalcChoiceText + ")";
            }
        }
        public decimal LpDividends { get; set; }
        public decimal LpBasePreference { get; set; }
        public decimal LpTotal { get; set; }
        public decimal CcpCommonShares { get; set; }
        public decimal RedeemableShares { get; set; }
        public decimal Common { get; set; }
        public decimal Restricted { get; set; }
        public decimal CcpCommonProrata { get; set; }
        public decimal CcpDividends { get; set; }
        public decimal CcpBasePreference { get; set; }
        public decimal CcpTotal { get; set; }
        public decimal RedemptionDividend { get; set; }
        public decimal RedemptionBasePreference { get; set; }
        public decimal RedemptionTotal { get; set; }
        public decimal OptCommonShares { get; set; }
        public decimal OptDividendPreference { get; set; }
        public decimal OptDividend { get; set; }
        public decimal OptProrata { get; set; }
        public decimal OptBasePreference { get; set; }
        public decimal OptTotal { get; set; }
        public decimal PriceCommonShare { get; set; }
        public CalcChoice CalcChoice { get; set; } //CalcChoice enum
        public bool IsPrefered { get; set; }
        public decimal PoPreference { get; set; }
        public decimal PoDividend { get; set; }
        public decimal PoTotal { get; set; }
        public decimal PoPercentage { get; set; }
        public short Seniority { get; set; }
        public string SeniorityDesc { get; set; }
        public OptDecision LiquidationDecision { get; set; } //OptDecision enum
        public bool IsParticipating { get; set; }
        public decimal? PercentCap { get; set; }
        public decimal? FixedCap { get; set; }
        public decimal? SeriesCap { get; set; }
        public bool? IncludeDivCap { get; set; }
        public CapChoice SeriesCapChoice { get; set; } //CapChoice enum
        public string CalcChoiceText { get { return GetCalcChoiceText(); } }
        public string Color { get; set; }
        public decimal orgCcpBasePref { get; set; }
        public decimal orgLpDividend { get; set; }
        public decimal orgCcpDividend { get; set; }
        public decimal orgCcpShares { get; set; }
        public decimal orgCcpProRata { get; set; }
        public string FromID { get; set; }
        public decimal? FromPrice { get; set; }
        public SecurityIssueTypes? FromType { get; set; } //SecurityIssueTypes enum
        public bool? StockDivPaysIn { get; set; }
        public decimal? StockDivPaymentType { get; set; }
        public decimal StockDivPIK { get; set; }
        public decimal? Delta { get; set; }
        public bool IncludeInLiq { get; set; }
        public decimal? BasePrefPrice { get; set; }
        public Guid UniqueID { get; set; }
        public DateTime IssueDate { get; set; }
        public int IssueCnt { get; set; }
        public SecurityIssueTypes IssueType { get; set; } //SecurityIssueTypes enum
        public decimal CostBasis { get; set; }
        public string ID { get; set; }
        public bool IsRedeemable { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal ConvFactor { get; set; }
        public string OrgSeriesID { get; set; }
        public decimal OutcomeAmount { get; set; }
        public decimal ConverteCommonAmount { get; set; }

        #region Outcome Analysis Reporting Variables
        public bool HasCap { get; set; }
        public bool LastRow { get; set; }
        #endregion
        public Outcome()
        {
            PriceCommonShare = 0;
            UniqueID = Guid.NewGuid();
        }
        public Outcome(string curSeriesName, decimal curLPDividends, decimal curLPBasePreference,
                        decimal curCCPCommonShares, decimal curCCPDividends, decimal curCCPBasePreference,
                        decimal curRestricted, decimal curCommon, string curIssueID, int curInvestorID, string curSeriesID,
                        string curIssueName, string curInvestorName, decimal curRedDividends, decimal curRedBasePreference,
                        bool curIsPreferred, short curSeniority, bool isParticipating, decimal? percentCap, decimal? fixedCap,
                        decimal? seriesCap, bool? includeDivCap, string fromWarrant, decimal? fromWarPrice,
                        bool? stockDivPaysIn, decimal? stockDivPaymentType, decimal? delta, decimal? basePrefPrice, SecurityIssueTypes? fromType,
                        DateTime issueDate, int issueCnt, bool isRedeem, decimal pricePerUnit, decimal convFactor)
        {
            BasePrefPrice = basePrefPrice;
            IsParticipating = isParticipating;
            SeriesName = curSeriesName;
            LpDividends = curLPDividends;
            LpBasePreference = curLPBasePreference;
            CcpCommonShares = curCCPCommonShares;
            CcpDividends = curCCPDividends;
            CcpBasePreference = curCCPBasePreference;
            Restricted = curRestricted;
            Common = curCommon;
            IssueID = curIssueID;
            InvestorID = curInvestorID;
            OrgSeriesID = SeriesID = curSeriesID;
            InvestorName = curInvestorName;
            IssueName = curIssueName;
            RedemptionBasePreference = curRedBasePreference;
            RedemptionDividend = curRedDividends;
            IsPrefered = curIsPreferred;
            Seniority = curSeniority;
            PercentCap = percentCap;
            FixedCap = fixedCap;
            SeriesCap = seriesCap;
            IncludeDivCap = includeDivCap;

            StockDivPaymentType = stockDivPaymentType;
            StockDivPaysIn = stockDivPaysIn;


            FromID = fromWarrant;
            FromPrice = fromWarPrice;
            FromType = fromType;
            Delta = delta;
            IssueDate = issueDate;

            IssueCnt = issueCnt;
            IsRedeemable = isRedeem;
            PricePerUnit = pricePerUnit;
            ConvFactor = convFactor;

            SetupOutcome();
        }

        [Transaction]
        public void SetupOutcome()
        {
            UniqueID = Guid.NewGuid();

            // Save orginal values for range calc
            orgCcpBasePref = CcpBasePreference;
            orgCcpDividend = CcpDividends;
            orgCcpShares = CcpCommonShares;
            orgCcpProRata = CcpCommonProrata;
            orgLpDividend = LpDividends;

            StockDivPIK = 0;
            IncludeInLiq = false;
            PriceCommonShare = 0;

            // Handle stock dividend
            if (StockDivPaysIn != null)
                if ((bool)StockDivPaysIn)
                    if (StockDivPaymentType != null)
                    {
                        // Per Danny
                        LpDividends = 0;
                        CcpDividends = 0;
                    }
        }

        [Transaction]
        public void ResetValues()
        {
            // Reset orginal values for range calc
            CcpBasePreference = orgCcpBasePref;
            CcpDividends = orgCcpDividend;
            CcpCommonShares = orgCcpShares;
            CcpCommonProrata = orgCcpProRata;
            LpDividends = orgLpDividend;

            StockDivPIK = 0;
            IncludeInLiq = false;
            //			PriceCommonShare = 0;

            // Handle stock dividend
            if (StockDivPaysIn != null)
                if ((bool)StockDivPaysIn)
                    if (StockDivPaymentType != null)
                    {
                        // Per Danny
                        LpDividends = 0;
                        CcpDividends = 0;
                    }

        }

        [Transaction]
        public void CalculateTotals(bool setChoice)
        {
            // Calculate liquidation preference total
            LpTotal = LpDividends + LpBasePreference;

            // Calculate redemption total
            RedemptionTotal = RedemptionDividend + RedemptionBasePreference;

            // Calculate Common total
            CcpCommonProrata = CcpCommonShares * PriceCommonShare;
            CcpTotal = CcpCommonProrata + CcpBasePreference + CcpDividends;

            if (setChoice)
            {
                if (((CcpTotal == LpTotal) && (CcpTotal == RedemptionTotal)) ||
                    ((LpTotal > CcpTotal) && (LpTotal > RedemptionTotal)) ||
                    ((LpTotal > CcpTotal) && (LpTotal == RedemptionTotal)))
                {
                    if (!IsRedeemable)
                        CalcChoice = CalcChoice.Liquidation;
                    else
                        CalcChoice = CalcChoice.Redeem;
                }
                if (((RedemptionTotal > LpTotal) && (RedemptionTotal > CcpTotal)) ||
                    ((RedemptionTotal > LpTotal) && (RedemptionTotal == CcpTotal)))
                    CalcChoice = CalcChoice.Redeem;
                if ((CcpTotal > LpTotal) && (CcpTotal > RedemptionTotal))
                    CalcChoice = CalcChoice.Convert;
                if ((CcpTotal > LpTotal) && (CcpTotal == RedemptionTotal))
                    CalcChoice = CalcChoice.Redeem;
                if ((CalcChoice == CalcChoice.Convert) && (CcpTotal == LpTotal))
                    CalcChoice = CalcChoice.Liquidation;
                //if ((CalcChoice == CapControls.Common.CalcChoice.Convert) && (CcpTotal == LpTotal))
                //    CalcChoice = CapControls.Common.CalcChoice.Liquidation;


            }

            OptProrata = 0;
            if (CalcChoice == CalcChoice.Liquidation)
            {
                OptCommonShares = 0;
                OptDividendPreference = LpTotal;
                OptDividend = LpDividends;
                OptTotal = LpTotal;
                OptBasePreference = LpBasePreference;
            }
            else
            {
                if (CalcChoice == CalcChoice.Convert)
                {
                    OptCommonShares = CcpCommonShares;
                    OptTotal = CcpTotal;
                    OptBasePreference = CcpBasePreference;
                    OptProrata = CcpCommonProrata;

                    if (SeriesCap == null)
                    {
                        OptTotal = CcpTotal;
                        OptDividendPreference = CcpDividends + CcpBasePreference;
                        OptDividend = CcpDividends;
                    }
                    else
                    {
                        // using short vars to match spec formulas
                        decimal a = CcpCommonProrata;
                        decimal b = CcpBasePreference;
                        decimal c = CcpDividends;
                        decimal d = a + b + c;
                        decimal e = a + b;
                        decimal f = a + c;
                        decimal z = (decimal)SeriesCap;

                        // Handle series caps
                        if (IncludeDivCap == null)
                            IncludeDivCap = false;

                        if ((bool)IncludeDivCap)
                        {
                            //                            if (f > z)
                            if (f > z + c)
                            {
                                OptTotal = f;
                                SeriesCapChoice = CapChoice.ConvertPlusDiv;

                                if (CcpDividends == 0)
                                    SeriesCapChoice = CapChoice.Convert;

                                OptDividendPreference = CcpDividends;
                                OptDividend = CcpDividends;
                            }
                            else if (d < z)
                            {
                                OptTotal = d;
                                SeriesCapChoice = CapChoice.ConvertBelowCap;
                                OptDividendPreference = CcpDividends + CcpBasePreference;
                                OptDividend = CcpDividends;
                            }
                            else
                            {
                                OptTotal = z;
                                SeriesCapChoice = CapChoice.CappedTotal;
                                OptDividendPreference = (decimal)SeriesCap;
                                OptDividend = CcpDividends;

                                OptCommonShares = 0;
                            }
                        }
                        else
                        {
                            //                            if (a > z)  //this was removed for the "institutional bug on capping per Charles and Bharat and Dave.
                            if (a > z + c)
                            {
                                SeriesCapChoice = CapChoice.ConvertPlusDiv;
                                OptTotal = f;

                                if (CcpDividends == 0)
                                {
                                    SeriesCapChoice = CapChoice.Convert;
                                }
                                OptDividendPreference = CcpDividends;
                                OptDividend = CcpDividends;
                            }
                            else if (e < z)
                            {
                                OptTotal = d;
                                SeriesCapChoice = CapChoice.ConvertBelowCap;
                                OptDividendPreference = CcpDividends + CcpBasePreference;
                                OptDividend = CcpDividends;
                            }
                            else
                            {
                                SeriesCapChoice = CapChoice.CapDividend;
                                OptTotal = z + c;

                                if (CcpDividends == 0)
                                {
                                    SeriesCapChoice = CapChoice.CappedTotal;
                                }

                                OptCommonShares = 0;
                                OptDividendPreference = CcpDividends + (decimal)SeriesCap;
                                OptDividend = CcpDividends;
                            }
                        }
                        //Handle new scenario in which liq pref is better choice after cap application
                        //Privalia is the company that triggered this issue

                        if (OptTotal < RedemptionTotal)
                        {
                            OptCommonShares = 0;
                            OptDividendPreference = RedemptionTotal;
                            OptDividend = RedemptionDividend;
                            OptTotal = RedemptionTotal;
                            OptBasePreference = RedemptionBasePreference;

                            if (setChoice)
                                CalcChoice = CalcChoice.Redeem;

                        }
                        else if (OptTotal < LpTotal)
                        {
                            OptCommonShares = 0;
                            OptDividendPreference = LpTotal;
                            OptDividend = LpDividends;
                            OptTotal = LpTotal;
                            OptBasePreference = LpBasePreference;
                            if (setChoice)
                                CalcChoice = CalcChoice.Liquidation;
                        }
                    }
                }
                else
                {
                    OptCommonShares = 0;
                    OptDividendPreference = RedemptionTotal;
                    OptDividend = RedemptionDividend;
                    OptTotal = RedemptionTotal;
                    OptBasePreference = RedemptionBasePreference;
                }
            }

            // Handle stock dividend
            if (StockDivPaysIn != null)
                if ((bool)StockDivPaysIn)
                    if (StockDivPaymentType != null)
                    {
                        if (StockDivPaymentType == -1)
                        {
                            if (PriceCommonShare > 0)
                                StockDivPIK = orgLpDividend / PriceCommonShare;
                        }
                        else
                        {
                            if (StockDivPaymentType > 0)
                                StockDivPIK = orgLpDividend / (decimal)StockDivPaymentType;
                        }

                        // Per Danny we should always round
                        StockDivPIK = Math.Round(StockDivPIK);
                    }
        }

        [Trace]
        private string GetCalcChoiceText()
        {
            string txt = "";
            if (CalcChoice == CalcChoice.Convert)
            {
                if (IsParticipating)
                    txt = "Convert and Participate";
                else
                    txt = "Convert";

                if (SeriesCap != null)
                {
                    if (SeriesCapChoice == CapChoice.ConvertBelowCap)
                        txt = "Convert and Participate (below cap)";
                    else if (SeriesCapChoice == CapChoice.CappedTotal)
                        txt = "Capped Total";
                    else if (SeriesCapChoice == CapChoice.Convert)
                        txt = "Convert";
                    else if (SeriesCapChoice == CapChoice.CapDividend)
                        txt = "Capped Total Plus Dividends";
                    else if (SeriesCapChoice == CapChoice.ConvertPlusDiv)
                        txt = "Convert plus dividends";
                }
            }
            else if (CalcChoice == CalcChoice.Redeem)
                txt = "Redeem";
            else if (CalcChoice == CalcChoice.Liquidation)
                txt = "Liquidation";

            return txt;
        }
    }

}

