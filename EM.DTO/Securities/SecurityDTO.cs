using System;
using System.Collections.Generic;
using EM.DTO.Accounting.ValuationAssumptions;

namespace EM.DTO.Securities
{
    public class SecurityDTO
    {
        public int Id { get; set; }
        public string SecurityType { get; set; } // enum
        public string Series { get; set; }
        public string TickerSymbol { get; set; }
        public string ISIN { get; set; }
        public StockExchangeDTO StockExchange { get; set; } 
        public string SecurityName { get; set; }
        public int? NextCertificateNumber { get; set; }
        public DateTime? DateCreated { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string CertificatePrefix { get; set; }
        public decimal CurrentAuthorizedShares { get; set; }
        public decimal TreasuryShares { get; set; }
        public decimal TotalOutstandingShares { get; set; }
        public bool VotingRights { get; set; }
        public decimal CurrentDividendRate { get; set; }
        public decimal CurrentDividendAmount { get; set; }
        public string ClientSecurityId { get; set; }
        public bool IncludeInBrokerInterface { get; set; }
        public decimal? ConversionPrice { get; set; }
        public int? ConversionSecurityId { get; set; }
        public decimal? ConversionShares { get; set; }
        public decimal? AdditionalConversionCostPerShare { get; set; }
        public decimal? ParValue { get; set; }
        public decimal? PrinicipalSum { get; set; }
        public decimal? InterestRate { get; set; }
        public int? TermMonths { get; set; }
        public bool GeneratedStockCertLink { get; set; }
        public bool DefaultLongShareSecurity { get; set; }
        public string GeneralBasis { get; set; } // enum
        public int SequenceNumber { get; set; }
        public string DisplaySecurityName
        {
            get
            {
                if (string.IsNullOrEmpty(Series))
                {
                    return SecurityName;
                }
                return SecurityName + " - " + Series;
            }
        }

        public List<MarketPriceDTO> MarketPrices { get; set; }
        public List<BlackoutPeriodDTO> BlackoutPeriods { get; set; }
        public List<VolatilityRateDTO> VolatilityRates { get; set; }
        public List<StockSplitDTO> StockSplits { get; set; }
        public List<AuthorizedSharesDTO> AuthorizedShares { get; set; }
        public DateTime? ClosedDate { get; set; }
        public string DividendsPaidConvertible { get; set; } = "Neither";
        public string DividendsPaidNonConvertible { get; set; } = "N";
        public int Seniority { get; set; } = 1;
        public bool? DividendCompounding { get; set; }
        public bool Participation { get; set; }
        public string DividendsAccrualFrequency { get; set; } = "NA";
        public decimal DividendYield { get; set; } = 0;
        public decimal ParticipationCapMultiple { get; set; }
        public decimal? PostMoneyValuation { get; set; }
        public decimal? PreMoneyValuation { get; set; }
        public decimal? VotingMultiple { get; set; }
        public bool ParticipationCap { get; set; }
        public string ParticipationCapBasis { get; set; } // enum

        public IList<SecurityRightsScheduleDTO> LiquidationRightsSchedule { get; set; } = new List<SecurityRightsScheduleDTO>();
        public IList<SecurityRightsScheduleDTO> RedemptionRightsSchedule { get; set; } = new List<SecurityRightsScheduleDTO>();
        public IList<SecurityRightsScheduleDTO> DividendRightsSchedule { get; set; } = new List<SecurityRightsScheduleDTO>();

        public bool LiquidationPreference { get; set; }
        public decimal? LiquidationPrefMultiple { get; set; }
        public DateTime? LiquidationPrefBeginDate { get; set; }
        public DateTime? LiquidationPrefExpirationDate { get; set; }
        public decimal? LiquidationPrefPricePerShare { get; set; }
        public bool? LiquidationPrefVariesOverTime { get; set; }

        public bool RedemptionRights { get; set; }
        public decimal? RedemptionMultiple { get; set; }
        public DateTime? RedemptionBeginDate { get; set; }
        public DateTime? RedemptionExpirationDate { get; set; }
        public bool? RedemptionVariesOverTime { get; set; }

        public bool DividendRights { get; set; }
        public string DividendPayout { get; set; } // enum
        //public bool DividendCompounding { get; set; }
        //public decimal CurrentDividendRate { get; set; }
        //public DividendsAccrualFrequencyType DividendsAccrualFrequency { get; set; }
        public string DividendAccuralDays { get; set; } // enum
        public DateTime? DividendStartDate { get; set; }
        public DateTime? DividendExpirationDate { get; set; }
        public string DividendsPaidIn { get; set; } // enum
        public bool? DividendRateVariesOverTime { get; set; }
        public bool? DividendPaidUponLiquidation { get; set; }
        public bool? DividendPaidUponConversion { get; set; }
        public bool? DividendPaidUponRedemption { get; set; }

        public SecurityDTO()
        {
            MarketPrices = new List<MarketPriceDTO>();
            BlackoutPeriods = new List<BlackoutPeriodDTO>();
            VolatilityRates = new List<VolatilityRateDTO>();
            StockSplits = new List<StockSplitDTO>();
            AuthorizedShares = new List<AuthorizedSharesDTO>();
        }
    }
}
