using System;
using System.Collections.Generic;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Brokers
{
    public class CompanyBrokerSettings : BaseEntity
    {
        public CompanyBrokerSettings()
        {
            LimitPriceChange = new Dictionary<bool, string>();
            BrokerFees = new List<CompanyBrokerFees>();
            CompanyBrokerTierSchedules = new List<CompanyBrokerTierSchedule>();
        }

        public int BrokerId { get; set; }
        public int CompanyId { get; set; }

        public string BrokerName { get;set; } // => bs__ems_company
        public bool ChargeForSameDaySale { get; set; }
        public bool ChargeForNonSameDaySale { get; set; }

        public bool NonSection16DefaultBroker { get; set; }
        public bool NonSection16DedicatedFixBroker { get; set; }
        public bool NonSection16FAFacilitatesSDS { get; set; }
        public bool NonSection16FAFacilitatesNonSDS { get; set; }
        public bool NonSection16BrokerSDS { get; set; }
        public bool NonSection16BrokerNonSDS { get; set; }

        public bool Section16DefaultBroker { get; set; }
        public bool Section16DedicatedFixBroker { get; set; }
        public bool Section16FAFacilitatesSDS { get; set; }
        public bool Section16FAFacilitatesNonSDS { get; set; }
        public bool Section16BrokerSDS { get; set; }
        public bool Section16BrokerNonSDS { get; set; }

        public bool SupportFixSellAll { get; set; }
        public bool SupportFixSellRemaining { get; set; }
        public bool SupportFixSellToCover { get; set; }

        public decimal MaxValueFixTransaction { get; set; }
        public decimal DWACRequestTiming { get; set; }
        public bool DWACEligible { get; set; }
        public decimal DWACNumber { get; set; }
        public int XCommissionCostPerShare { get; set; }

        public decimal MinimumCommissionAmount { get; set; }
        public decimal MaximumCommissionAmount { get; set; }

        public bool ChgMarginInterestSale { get; set; }
        public bool ChgMarginInterestNonSale { get; set; }

        public bool GTCLimitOrderSupported { get; set; }
        public bool DayLimitOrdersSupported { get; set; }
        public int GTCMonthsToExpire { get; set; }
        public int GTCDaysToExpire { get; set; }

        public bool CalculateSECSection31Fee { get; set; }
        public int STCPaddingsHRAmount { get; set; }
        public int MaxFixSSTCSHRAmount { get; set; }

        public string CommissionBasis { get; set; }
        public int MarginIntYearDays { get; set; }
        public int MarginIntLoanOutDays { get; set; }
        public bool MarginInterestBasisGrantPrice { get; set; }
        public bool MarginInterestBasisTaxes { get; set; }
        public bool MarginInterestBasisFees { get; set; }
        public bool StopFixExpireLimitCancelOrdMsg { get; set; }
        public bool SupportMinPriceIncrementFlag { get; set; }
        public decimal? MinPriceIncrement { get; set; }
        public string MinPriceIncrementErrorMsg { get; set; }
        public byte[] FacilitationAccountNbr { get; set; }
        // FacilitationAccountNBR
        public bool ProrateCommissionOnPartialFill { get; set; }
        //public bool SuppressFIXTransmissionsExpiredDayLimit { get; set; }
        public string ShareOrDollarAmountCode { get; set; }
        public Dictionary<bool, string> LimitPriceChange { get; set; }
        public List<CompanyBrokerFees> BrokerFees { get; set; }
        public List<CompanyBrokerTierSchedule> CompanyBrokerTierSchedules { get; set; }
        public int? StcBufferAmount { get; set; }
        public bool RequireSamePaymentMethod { get; set; }

        public CompanyBrokerSettings(int brokerId, int companyId, string brokerName, bool chargeForSameDaySale, bool chargeForNonSameDaySale, bool nonSection16BrokerNonSDS, bool section16DefaultBroker, bool section16DedicatedFixBroker, bool section16FAFacilitatesSDS,
                                     bool section16FAFacilitatesNonSDS, bool section16BrokerSDS, bool section16BrokerNonSDS, bool supportFixSellAll,
                                     bool supportFixSellRemaining, bool supportFixSellToCover, decimal maxValueFixTransaction, decimal dWACRequestTiming,
                                     bool dWACEligible, decimal dWACNumber, int xCommissionCostPerShare, decimal minimumCommissionAmount, decimal maximumCommissionAmount,
                                     bool chgMarginInterestSale, bool chgMarginInterestNonSale, bool gTCLimitOrderSupported, bool dayLimitOrdersSupported,
                                     int gTCMonthsToExpire, int gTCDaysToExpire, bool calculateSECSection31Fee, int sTCPaddingsHRAmount, int maxFixSSTCSHRAmount,
                                     string commissionBasis, int marginIntYearDays, int marginIntLoanOutDays, bool marginInterestBasisGrantPrice, bool marginInterestBasisTaxes,
                                     bool marginInterestBasisFees, bool stopFixExpireLimitCancelOrdMsg, string shareordollaramountcode, bool supportMinPriceIncrementFlag,decimal? minPriceIncrement,
                                     string minPriceIncrementErrorMsg, byte[] facilitationAccountNbr)
        {
            LimitPriceChange = new Dictionary<bool, string>();
            BrokerFees = new List<CompanyBrokerFees>();
            CompanyBrokerTierSchedules = new List<CompanyBrokerTierSchedule>();

            BrokerId = brokerId;
            CompanyId = companyId;
            BrokerName = BrokerName;
            ChargeForSameDaySale = chargeForSameDaySale;
            ChargeForNonSameDaySale = chargeForNonSameDaySale;
            NonSection16DefaultBroker = NonSection16DefaultBroker;
            NonSection16DedicatedFixBroker = NonSection16DedicatedFixBroker;
            NonSection16FAFacilitatesSDS = NonSection16FAFacilitatesSDS;
            NonSection16FAFacilitatesNonSDS = NonSection16FAFacilitatesNonSDS;
            NonSection16BrokerSDS = NonSection16BrokerSDS;
            NonSection16BrokerNonSDS = NonSection16BrokerNonSDS;
            Section16DefaultBroker = section16DefaultBroker;
            Section16DedicatedFixBroker = section16DedicatedFixBroker;
            Section16FAFacilitatesSDS = section16FAFacilitatesSDS;
            Section16FAFacilitatesNonSDS = section16FAFacilitatesNonSDS;
            Section16BrokerSDS = section16BrokerSDS;
            Section16BrokerNonSDS = section16BrokerNonSDS;
            SupportFixSellAll = supportFixSellAll;
            SupportFixSellRemaining = supportFixSellRemaining;
            SupportFixSellToCover = supportFixSellToCover;
            MaxValueFixTransaction = maxValueFixTransaction;
            DWACRequestTiming = dWACRequestTiming;
            DWACEligible = dWACEligible;
            DWACNumber = dWACNumber;
            XCommissionCostPerShare = xCommissionCostPerShare;
            MinimumCommissionAmount = minimumCommissionAmount;
            MaximumCommissionAmount = maximumCommissionAmount;
            ChgMarginInterestSale = chgMarginInterestSale;
            ChgMarginInterestNonSale = chgMarginInterestNonSale;
            GTCLimitOrderSupported = gTCLimitOrderSupported;
            DayLimitOrdersSupported = dayLimitOrdersSupported;
            GTCMonthsToExpire = gTCMonthsToExpire;
            GTCDaysToExpire = gTCDaysToExpire;
            CalculateSECSection31Fee = calculateSECSection31Fee;
            STCPaddingsHRAmount = sTCPaddingsHRAmount;
            MaxFixSSTCSHRAmount = maxFixSSTCSHRAmount;
            CommissionBasis = commissionBasis;
            MarginIntYearDays = marginIntYearDays;
            MarginIntLoanOutDays = marginIntLoanOutDays;
            MarginInterestBasisGrantPrice = marginInterestBasisGrantPrice;
            MarginInterestBasisTaxes = marginInterestBasisTaxes;
            MarginInterestBasisFees = marginInterestBasisFees;
            StopFixExpireLimitCancelOrdMsg = stopFixExpireLimitCancelOrdMsg;
            ShareOrDollarAmountCode = shareordollaramountcode;
            SupportMinPriceIncrementFlag = supportMinPriceIncrementFlag;
            MinPriceIncrement = minPriceIncrement;
            MinPriceIncrementErrorMsg = minPriceIncrementErrorMsg;
            FacilitationAccountNbr = facilitationAccountNbr;
        }

        [Transaction]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}