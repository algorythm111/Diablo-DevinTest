using System;
using System.Linq.Expressions;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class SecurityEnumTranslator
    {
        [Transaction]
        public SecurityType TranslateSecurityType(string securityType)
        {
            if (securityType.ToUpper().Trim() == "COMMON STOCK") return SecurityType.CommonStock;
            if (securityType.ToUpper().Trim() == "CONVERTIBLE DEBT") return SecurityType.ConvertibleDebt;
            if (securityType.ToUpper().Trim() == "SAFE") return SecurityType.Safe;
            if (securityType.ToUpper().Trim() == "PREFERRED STOCK - CONVERTIBLE") return SecurityType.PreferredStockConvertible;
            if (securityType.ToUpper().Trim() == "PREFERRED STOCK - NONCONVERTIBLE") return SecurityType.PreferredStockNonConvertible;
            throw new ArgumentException("Cannot translate " + securityType + " to a SecurityType enum");
        }

        [Transaction]
        public int TranslateSecurityType(SecurityType? securityType)
        {
            if (securityType == SecurityType.CommonStock) return 12;
            if (securityType == SecurityType.PreferredStockConvertible) return 13;
            if (securityType == SecurityType.PreferredStockNonConvertible) return 500;
            if (securityType == SecurityType.ConvertibleDebt) return 184;
            if (securityType == SecurityType.Safe) return 185;
            throw new ArgumentException("Cannot translate security type to look up id");
        }

        [Transaction]
        public GeneralBasis TranslateGeneralBasis(string code)
        {
            if (code.ToUpper().Trim() == "A") return GeneralBasis.Average;
            if (code.ToUpper().Trim() == "C") return GeneralBasis.Close;
            if (code.ToUpper().Trim() == "S") return GeneralBasis.Special;
            throw new ArgumentException("Cannot translate " + code + " to a GeneralBasis enum");
        }

        [Transaction]
        public string TranslateGeneralBasis(GeneralBasis code)
        {
            if (code == GeneralBasis.Average) return "A";
            if (code == GeneralBasis.Close) return "C";
            if (code == GeneralBasis.Special) return "S";
            throw new ArgumentException("Could not translate General Basis enum to code");
        }

        [Transaction]
        public IssueStatus TranslateIssueStatus(string code)
        {
            if (code.ToUpper().Trim() == "A") return IssueStatus.Active;
            if (code.ToUpper().Trim() == "C") return IssueStatus.Cancelled;
            if (code.ToUpper().Trim() == "R") return IssueStatus.Repurchased;
            if (code.ToUpper().Trim() == "T") return IssueStatus.Transferred;
            if (code.ToUpper().Trim() == "S") return IssueStatus.Split;
            throw new ArgumentException("Cannot translate " + code + " to a IssueStatus enum");
        }

        [Transaction]
        public Expression<Func<string, IssueStatus>> GetIssueStatusSelector()
        {
            return code => code.ToUpper().Trim() == "A" ? IssueStatus.Active
                         : code.ToUpper().Trim() == "C" ? IssueStatus.Cancelled
                         : code.ToUpper().Trim() == "R" ? IssueStatus.Repurchased
                         : code.ToUpper().Trim() == "T" ? IssueStatus.Transferred
                         : code.ToUpper().Trim() == "S" ? IssueStatus.Split
                         : default;
        }

        [Transaction]
        public string TranslateIssueStatus(IssueStatus code)
        {
            if (code == IssueStatus.Active) return "A";
            if (code == IssueStatus.Cancelled) return "C";
            if (code == IssueStatus.Repurchased) return "R";
            if (code == IssueStatus.Transferred) return "T";
            if (code == IssueStatus.Split) return "S";
            throw new ArgumentException("Could not translate IssueStatus enum to code");
        }

        [Transaction]
        public SeedCapitalSecurityIssueStatus TranslateSeedCapitalSecurityIssueStatus(string code)
        {
            if (code.ToUpper().Trim() == "P") return SeedCapitalSecurityIssueStatus.Pending;
            if (code.ToUpper().Trim() == "A") return SeedCapitalSecurityIssueStatus.Active;
            if (code.ToUpper().Trim() == "C") return SeedCapitalSecurityIssueStatus.Converted;
            if (code.ToUpper().Trim() == "H") return SeedCapitalSecurityIssueStatus.CashRepayment;
            if (code.ToUpper().Trim() == "D") return SeedCapitalSecurityIssueStatus.Deleted;
            throw new ArgumentException($"Cannot translate {code} to a ConvertibleSecurityIssueStatus enum");
        }

        [Transaction]
        public string TranslateSeedCapitalSecurityIssueStatus(SeedCapitalSecurityIssueStatus code)
        {
            if (code == SeedCapitalSecurityIssueStatus.Pending) return "P";
            if (code == SeedCapitalSecurityIssueStatus.Active) return "A";
            if (code == SeedCapitalSecurityIssueStatus.Converted) return "C";
            if (code == SeedCapitalSecurityIssueStatus.CashRepayment) return "H";
            if (code == SeedCapitalSecurityIssueStatus.Deleted) return "D";
            throw new ArgumentException("Could not translate ConvertibleSecurityIssueStatus enum to code");
        }

        [Transaction]
        public IssueType TranslateIssueType(string code)
        {
            if (code.ToUpper().Trim() == "D") return IssueType.Dividend;
            if (code.ToUpper().Trim() == "E") return IssueType.OptionExercise;
            if (code.ToUpper().Trim() == "O") return IssueType.OptionRepurchase;
            if (code.ToUpper().Trim() == "P") return IssueType.Purchase;
            if (code.ToUpper().Trim() == "R") return IssueType.RestrictedStock;
            if (code.ToUpper().Trim() == "A") return IssueType.SARExercise;
            if (code.ToUpper().Trim() == "S") return IssueType.StockSale;
            if (code.ToUpper().Trim() == "W") return IssueType.WarrantExercise;
            if (code.ToUpper().Trim() == "N") return IssueType.TransferredShares;
            if (code.ToUpper().Trim() == "C") return IssueType.ConvertibleDebtIssuance;
            if (code.ToUpper().Trim() == "F") return IssueType.SafeIssuance;
            if (code.Trim().Equals("G", StringComparison.InvariantCultureIgnoreCase))
            {
                return IssueType.ConversionSecurity;
            }
            throw new ArgumentException($"Cannot translate {code} to a IssueType enum");
        }

        [Transaction]
        public Expression<Func<string, IssueType?>> GetIssueTypeSelector()
        {
            return code => code.ToUpper().Trim() == "D" ? IssueType.Dividend
                         : code.ToUpper().Trim() == "E" ? IssueType.OptionExercise
                         : code.ToUpper().Trim() == "O" ? IssueType.OptionRepurchase
                         : code.ToUpper().Trim() == "P" ? IssueType.Purchase
                         : code.ToUpper().Trim() == "R" ? IssueType.RestrictedStock
                         : code.ToUpper().Trim() == "A" ? IssueType.SARExercise
                         : code.ToUpper().Trim() == "S" ? IssueType.StockSale
                         : code.ToUpper().Trim() == "W" ? IssueType.WarrantExercise
                         : code.ToUpper().Trim() == "N" ? IssueType.TransferredShares
                         : code.ToUpper().Trim() == "C" ? IssueType.ConvertibleDebtIssuance
                         : code.ToUpper().Trim() == "F" ? IssueType.SafeIssuance
                         : code.ToUpper().Trim() == "G" ? IssueType.ConversionSecurity
                         : (IssueType?)null;
        }

        [Transaction]
        public string TranslateIssueType(IssueType code)
        {
            if (code == IssueType.Dividend) return "D";
            if (code == IssueType.OptionExercise) return "E";
            if (code == IssueType.OptionRepurchase) return "O";
            if (code == IssueType.Purchase) return "P";
            if (code == IssueType.RestrictedStock) return "R";
            if (code == IssueType.SARExercise) return "A";
            if (code == IssueType.StockSale) return "S";
            if (code == IssueType.WarrantExercise) return "W";
            if (code == IssueType.TransferredShares) return "N";
            if (code == IssueType.ConvertibleDebtIssuance) return "C";
            if (code == IssueType.SafeIssuance) return "F";
            if (code == IssueType.ConversionSecurity) { return "G"; }
            throw new ArgumentException("Could not translate IssueType enum to code");
        }

        [Transaction]
        public string TranslateJobStatus(JobStatus? code)
        {
            if (code == JobStatus.Pending) return "P";
            if (code == JobStatus.CompletedSuccessfully) return "C";
            if (code == JobStatus.Running) return "R";
            if (code == JobStatus.CompletedWithErrors) return "F";
            throw new ArgumentException("Could not translate JobStatus enum to code");
        }

        [Transaction]
        public JobStatus TranslateJobStatu(string code)
        {
            if (string.IsNullOrEmpty(code)) return JobStatus.Unknown;
            if (code == "P") return JobStatus.Pending;
            if (code == "F") return JobStatus.CompletedWithErrors;
            if (code == "C") return JobStatus.CompletedSuccessfully;
            if (code == "R") return JobStatus.Running;
            throw new ArgumentException("Could not translate code to JobStatus enum.");
        }

        [Transaction]
        public string TranslateMarketPriceTransactionType(MarketPriceTransactionType code)
        {
            if (code == MarketPriceTransactionType.OptionGrantPrice) return "OGRANTPRICE";
            if (code == MarketPriceTransactionType.OptionPaymentShares) return "OPAYMENTSHARES";
            if (code == MarketPriceTransactionType.OptionTaxableCompensation) return "OTAXCOMP";
            if (code == MarketPriceTransactionType.RestrictedStockGrantPrice) return "RGRANTPRICE";
            if (code == MarketPriceTransactionType.RestrictedStockPaymentShares) return "RPAYMENTSHARES";
            if (code == MarketPriceTransactionType.RestrictedTaxableCompensation) return "RTAXCOMP";
            if (code == MarketPriceTransactionType.SARAppreciation) return "SAR";
            if (code == MarketPriceTransactionType.LastKnownGood) return "LASTKNOWNGOOD";
            if (code == MarketPriceTransactionType.eGrantDateFMV) return "EGRANTPRICE";
            if (code == MarketPriceTransactionType.ePurchaseDate) return "PURCHASEDATE";
            if (code == MarketPriceTransactionType.eBeginOfPeriods) return "BEGINOFPERIODS";
            if (code == MarketPriceTransactionType.PiuGrantDateFmv) return "PGRANTPRICE";
            throw new ArgumentException("Could not translate code to MarketPriceTransactionType enum");
        }

        [Transaction]
        public MarketPriceTransactionType TranslateMarketPriceTransactionType(string code)
        {
            if (code == "OGRANTPRICE") return MarketPriceTransactionType.OptionGrantPrice;
            if (code == "OPAYMENTSHARES") return MarketPriceTransactionType.OptionPaymentShares;
            if (code == "OTAXCOMP") return MarketPriceTransactionType.OptionTaxableCompensation;
            if (code == "RGRANTPRICE") return MarketPriceTransactionType.RestrictedStockGrantPrice;
            if (code == "RPAYMENTSHARES") return MarketPriceTransactionType.RestrictedStockPaymentShares;
            if (code == "RTAXCOMP") return MarketPriceTransactionType.RestrictedTaxableCompensation;
            if (code == "SAR") return MarketPriceTransactionType.SARAppreciation;
            if (code == "LASTKNOWNGOOD") return MarketPriceTransactionType.LastKnownGood;
            if (code == "EGRANTPRICE") return MarketPriceTransactionType.eGrantDateFMV;
            if (code == "PURCHASEDATE") return MarketPriceTransactionType.ePurchaseDate;
            if (code == "BEGINOFPERIODS") return MarketPriceTransactionType.eBeginOfPeriods;
            if (code == "PGRANTPRICE") return MarketPriceTransactionType.PiuGrantDateFmv;
            throw new ArgumentException("Could not translate code to MarketPriceTransactionType enum");
        }

        [Transaction]
        public ParticipationCapBasis? TranslateParticipationCapBasis(string participationCapBasis)
        {
            switch (participationCapBasis)
            {
                case null: return null;
                case "F": return ParticipationCapBasis.FixedPricePerShare;
                case "P": return ParticipationCapBasis.PercentageOfOriginalPrice;
                default: throw new ArgumentException("Cannot translate " + participationCapBasis + " to a ParticipationCapBasis enum");
            }
        }

        [Transaction]
        public string TranslateParticipationCapBasis(ParticipationCapBasis? participationCapBasis)
        {
            switch (participationCapBasis)
            {
                case null: return null;
                case ParticipationCapBasis.FixedPricePerShare: return "F";
                case ParticipationCapBasis.PercentageOfOriginalPrice: return "P";
                default: throw new ArgumentException("Cannot translate ParticipationCapBasis");
            }
        }

        [Transaction]
        public SecurtiyScheduleType TranslateSecurityScheduleType(string securtiyRightsScheduleTypeCode)
        {
            switch (securtiyRightsScheduleTypeCode)
            {
                case "L": return SecurtiyScheduleType.Liquidation;
                case "R": return SecurtiyScheduleType.Redemption;
                case "D": return SecurtiyScheduleType.Dividend;
                default: throw new ArgumentException("Cannot translate " + securtiyRightsScheduleTypeCode + " to a SecurtiyRightsScheduleType enum");
            }
        }

        [Transaction]
        public string TranslateSecurityScheduleType(SecurtiyScheduleType securtiyRightsScheduleType)
        {
            switch (securtiyRightsScheduleType)
            {
                case SecurtiyScheduleType.Liquidation: return "L";
                case SecurtiyScheduleType.Redemption: return "R";
                case SecurtiyScheduleType.Dividend: return "D";
                default: throw new ArgumentException("Cannot translate SecurtiyRightsScheduleType");
            }
        }

        [Transaction]
        public DividendPayout? TranslateDividendPayout(string dividendPayoutCode)
        {
            switch (dividendPayoutCode)
            {
                case null: return null;
                case "A": return DividendPayout.InterestAccrues;
                case "P": return DividendPayout.InterestPaid;
                default: throw new ArgumentException("Cannot translate " + dividendPayoutCode + " to a DividendPayout enum");
            }
        }

        [Transaction]
        public string TranslateDividendPayout(DividendPayout? dividendPayout)
        {
            switch (dividendPayout)
            {
                case null: return null;
                case DividendPayout.InterestAccrues: return "A";
                case DividendPayout.InterestPaid: return "P";
                default: throw new ArgumentException("Cannot translate DividendPayout");
            }
        }

        [Transaction]
        public DividendsPaidIn? TranslateDividendsPaidIn(string dividendsPaidInCode)
        {
            switch (dividendsPaidInCode)
            {
                case null: return null;
                case "C": return DividendsPaidIn.Cash;
                case "S": return DividendsPaidIn.Stock;
                default: throw new ArgumentException("Cannot translate " + dividendsPaidInCode + " to a DividendsPaidIn enum");
            }
        }

        [Transaction]
        public string TranslateDividendsPaidIn(DividendsPaidIn? dividendsPaidIn)
        {
            switch (dividendsPaidIn)
            {
                case null: return null;
                case DividendsPaidIn.Cash: return "C";
                case DividendsPaidIn.Stock: return "S";
                default: throw new ArgumentException("Cannot translate DividendsPaidIn");
            }
        }

        [Transaction]
        public DividendPaymentPriceCalculation? TranslateDividendPaymentPriceCalculation(string dividendPaymentPriceCalculationCode)
        {
            switch (dividendPaymentPriceCalculationCode)
            {
                case null: return null;
                case "F": return DividendPaymentPriceCalculation.FixedValue;
                case "M": return DividendPaymentPriceCalculation.FmvOfCommonAtPayout;
                case "C": return DividendPaymentPriceCalculation.ConversionPrice;
                default: throw new ArgumentException("Cannot translate " + dividendPaymentPriceCalculationCode + " to a DividendPaymentPriceCalculation enum");
            }
        }

        [Transaction]
        public string TranslateDividendPaymentPriceCalculation(DividendPaymentPriceCalculation? dividendPaymentPriceCalculation)
        {
            switch (dividendPaymentPriceCalculation)
            {
                case null: return null;
                case DividendPaymentPriceCalculation.FixedValue: return "F";
                case DividendPaymentPriceCalculation.FmvOfCommonAtPayout: return "M";
                case DividendPaymentPriceCalculation.ConversionPrice: return "C";
                default: throw new ArgumentException("Cannot translate DividendPaymentPriceCalculation");
            }
        }

        [Transaction]
        public LiquidationRightsPreference? TranslateLiquidationRightsPreference(string liquidationRightsPreferenceCode)
        {
            switch (liquidationRightsPreferenceCode)
            {
                case null: return null;
                case "M": return LiquidationRightsPreference.FixedMultiple;
                case "P": return LiquidationRightsPreference.FixedPricePerShare;
                case "V": return LiquidationRightsPreference.PreferenceVariesOverTime;
                default: throw new ArgumentException("Cannot translate " + liquidationRightsPreferenceCode + " to a LiquidationRightsPreference enum");
            }
        }

        [Transaction]
        public string TranslateLiquidationRightsPreference(LiquidationRightsPreference? liquidationRightsPreference)
        {
            switch (liquidationRightsPreference)
            {
                case null: return null;
                case LiquidationRightsPreference.FixedMultiple: return "M";
                case LiquidationRightsPreference.FixedPricePerShare: return "P";
                case LiquidationRightsPreference.PreferenceVariesOverTime: return "V";
                default: throw new ArgumentException("Cannot translate LiquidationRightsPreference");
            }
        }
    }
}
