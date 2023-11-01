using System;
using System.Collections.Generic;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Validation;
using FluentValidation.Results;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Securities
{
    public class Security : BaseEntity
    {
        public string SecurityName { get; set; }
        public int CompanyId { get; set; }
        public SecurityType? SecurityType { get; set; }
        public string Series { get; set; }
        public string TickerSymbol { get; set; }
        public string ISIN { get; set; }
        public StockExchange StockExchange { get; set; }
        public string StockExchangeCurrency { get; set; }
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
        public GeneralBasis GeneralBasis { get; set; }
        public int SequenceNumber { get; set; }
        public List<MarketPrice> MarketPrices { get; set; }
        public List<BlackoutPeriod> BlackoutPeriods { get; set; }
        public List<VolatilityRate> VolatilityRates { get; set; }
        public List<StockSplit> StockSplits { get; set; }
        public List<AuthorizedShares> AuthorizedShares { get; set; }
        public DateTime? ClosedDate { get; set; }
        public DividendsPaidUponType DividendsPaidConvertible { get; set; }
        public string DividendsPaidNonConvertible { get; set; } = "N";
        public int Seniority { get; set; } = 1;
        public decimal? LiquidationPrefMultiple { get; set; }
        public bool? DividendCompounding { get; set; }
        public bool Participation { get; set; }
        public DividendsAccrualFrequencyType DividendsAccrualFrequency { get; set; }
        public decimal DividendYield { get; set; } = 0;
        public decimal? ParticipationCapMultiple { get; set; }
        public decimal? PostMoneyValuation { get; set; }
        public decimal? PreMoneyValuation { get; set; }
        public decimal? VotingMultiple { get; set; }
        public bool ParticipationCap { get; set; }
        public ParticipationCapBasis? ParticipationCapBasis { get; set; }
        public bool ParticipationIncludeDividendsInCap { get; set; }

        public IList<SecuritySchedule> LiquidationRightsSchedules { get; set; } = new List<SecuritySchedule>();
        public IList<SecuritySchedule> RedemptionRightsSchedules { get; set; } = new List<SecuritySchedule>();
        public IList<SecuritySchedule> DividendRightsSchedules { get; set; } = new List<SecuritySchedule>();

        public bool LiquidationPreference { get; set; }
        public LiquidationRightsPreference? LiquidationRightsPreference { get; set; }
        public decimal? LiquidationPrefPricePerShare { get; set; }

        public bool RedemptionRights { get; set; }
        public decimal? RedemptionOriginalIssuePercent { get; set; }

        public bool DividendRights { get; set; }
        public DividendPayout? DividendPayout { get; set; }
        public decimal? DividendRate { get; set; }
        public AccrualDaysType? DividendAccrualDays { get; set; }
        public DividendsPaidIn? DividendsPaidIn { get; set; }
        public bool? DividendPaidUponLiquidation { get; set; }
        public bool? DividendPaidUponConversion { get; set; }
        public bool? DividendPaidUponRedemption { get; set; }
        public DividendPaymentPriceCalculation? DividendPaymentPriceCalc { get; set; }
        public decimal? DividendFixedValuePerShare { get; set; }

        public bool IsProposed { get; set; }

        public string StockExchangeCurrency { get; set; }

        public Security()
        {
            MarketPrices = new List<MarketPrice>();
            BlackoutPeriods = new List<BlackoutPeriod>();
            VolatilityRates = new List<VolatilityRate>();
            StockSplits = new List<StockSplit>();
            AuthorizedShares = new List<AuthorizedShares>();
            StockExchange = new StockExchange();
        }

        [Transaction]
        public ISaveResult Save(ISecuritiesRepository securityRepository, int userId, int roleId, int equityHolderId, IFeatureRepository featureRepository, ICompanyRepository companyRepository)
        {
            if (IsValid)
            {
                return securityRepository.SaveSecurity(this, userId, roleId, equityHolderId);
            }
            var result = Validate(featureRepository, companyRepository);
            if (IsValid)
            {
                return Save(securityRepository, userId, roleId, equityHolderId, featureRepository,companyRepository);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ISaveResult SaveRights(ISecuritiesRepository securityRepository, int userId, int roleId, int equityHolderId, IFeatureRepository featureRepository, ICompanyRepository companyRepository)
        {
            if (IsValid)
            {
                return securityRepository.PersistSecurityRights(this, userId, roleId, userId, 0);
            }
            var result = Validate(featureRepository, companyRepository);
            if (IsValid)
            {
                return SaveRights(securityRepository, userId, roleId, equityHolderId,featureRepository, companyRepository);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(result);
        }

        [Transaction]
        public ValidationResult Validate(IFeatureRepository featureRepository, ICompanyRepository companyRepository)
        {
            var validator = new SecurityValidator(featureRepository,companyRepository);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
