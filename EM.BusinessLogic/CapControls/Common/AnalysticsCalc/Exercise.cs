using System;
using System.Collections.Generic;
using EM.BusinessLogic.CapControls.Enum;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.CapControls.Common
{
    [Serializable]
    public class Exercise
    {
        public decimal Price { get; set; }
        public decimal Shares { get; set; }
        public decimal Amount { get; set; }
        public decimal Rights { get; set; }
        public decimal SARTotalCash { get; set; }
        public decimal SARAmount { get; set; }
        public bool Include { get; set; }
        public ExerciseTypes ExType { get; set; } //ExerciseTypes enum
        public decimal ConShares { get; set; }
        public decimal ConProceeds { get; set; }
        public decimal ConAvailableToConvert { get; set; }
        public decimal ConUnconverted { get; set; }
        public string ConvertsInto { get; set; }
        public bool ConvertsToCommon { get; set; }
        public int ConvertsSeniority { get; set; }
        public string ConvertsSeriesName { get; set; }
        public decimal TotalConDebtToPay { get; set; }
        public decimal ConAsIfConvertetal { get; set; }
        public DateTime IssueDate { get; set; }
        public decimal Issued { get; set; }
        public int InvestorID { get; set; }
        public string SeriesID { get; set; }
        public string SeriesName { get; set; }
        public string ID { get; set; }
        public decimal ExPrevious { get; set; }
        public Guid UniqueID { get; set; }
        public decimal CostBasis { get; set; }
        public bool IsAPFApplied { get; set; }
        public string AwardType { get; set; }
        public decimal VestTriggerMultiple { get; set; }
        public decimal PIUGrantPrice { get; set; }
        public Dictionary<decimal, decimal> GrantPriceVestTriggerMultiple { get; set; }
        public Exercise()
        {
            Include = false;
        }
        public Exercise(decimal curPrice, decimal curShares, ExerciseTypes curExType, decimal curRights,
                            decimal conShares, decimal conConverted, decimal conUnconverted,
                            string convertsInto, bool convertsCommon, int warSeniority, string convertSeriesName,
                            DateTime issueDate, int investorID, string securitySeriesID, string seriesName, string id,
                            decimal issued, decimal exPrev, bool isAPFApplied, string awardType, decimal  vestTriggerMultiple, 
                            decimal piuGrantPrice)
        {
            Include = false;
            Price = curPrice;
            Shares = curShares;
            ExType = curExType;
            Rights = curRights;
            ConShares = conShares;
            ConAvailableToConvert = conConverted;
            ConUnconverted = conUnconverted;
            ConvertsInto = convertsInto;
            ConvertsToCommon = convertsCommon;
            ExPrevious = exPrev;
            IsAPFApplied = isAPFApplied;

            if (ConvertsInto == null)
                ConvertsToCommon = true;

            ConvertsSeniority = warSeniority;
            ConvertsSeriesName = convertSeriesName;
            IssueDate = issueDate;
            InvestorID = investorID;
            SeriesID = securitySeriesID;
            SeriesName = seriesName;
            ID = id;
            Issued = issued;
            AwardType = awardType;
            VestTriggerMultiple = vestTriggerMultiple;
            PIUGrantPrice = piuGrantPrice;

            CalculateTotals(0);
        }

        [Trace]
        public void CalculateTotals(decimal curPPS)
        {
            if (AwardType.Contains("PIU"))
            {   
                //PIUGrantPrice comes from V_CC_GrantIssue view.  When PIUOutcome scenario is run or
                //investor Buy-in value per share is used to determine if the award is in the money or not,
                //price (exercisePrice in view) will hold the investor buy in value per share,  but the
                //transaction proceeds should be calculated using the original grant price on the award.
                //PIUGrantPrice will hold the original grant price on the award.
                Amount = PIUGrantPrice / VestTriggerMultiple * Shares;
            }
            else
            {
                Amount = Price * Shares;
            }
            
            ConProceeds = curPPS * ConShares;

            SARTotalCash = (curPPS - Price) * Rights;
           
            SARAmount = Price * Rights;

            if (SARTotalCash < 0)
                SARTotalCash = 0;
        }
    }
}
