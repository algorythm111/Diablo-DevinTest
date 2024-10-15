using System;
using System.Collections.Generic;
using EM.BusinessLogic.Companies;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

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
        public string FacilitationAccountNbr { get; set; }
        // FacilitationAccountNBR
        public bool ProrateCommissionOnPartialFill { get; set; }
        //public bool SuppressFIXTransmissionsExpiredDayLimit { get; set; }
        public string ShareOrDollarAmountCode { get; set; }
        public Dictionary<bool, string> LimitPriceChange { get; set; }
        public List<CompanyBrokerFees> BrokerFees { get; set; }
        public List<CompanyBrokerTierSchedule> CompanyBrokerTierSchedules { get; set; }
        public int? StcBufferAmount { get; set; }
        public bool RequireSamePaymentMethod { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}