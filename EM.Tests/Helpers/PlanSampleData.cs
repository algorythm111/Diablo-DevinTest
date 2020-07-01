using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using GrantActionSetup = EM.BusinessLogic.Plans.Enums.GrantActionSetup;

namespace EM.Tests.Helpers
{
    public static class PlanSampleData
    {
        public static StockIncentivePlan StockIncentivePlan()
        {
            var plan = new EM.BusinessLogic.Plans.StockIncentivePlan
            {
                AmortizeExpenseAsOf = ExpenseStartType.VestingStartDate,
                ApprovedByShareholders = false,
                CalculateVolatilityDynamically = false,
                CompanyId = 106371,
                CompanyPlanId = "",
                ComputeFairValueForPerformanceAwardsAsOf = ExpenseStartType.GrantDate,
                CurrentReserveShares = 1000000m,
                DefaultGrantActionSetup = GrantActionSetup.None,
                DividendEquivalentConfigurations =
                    new System.Collections.Generic.List<EM.BusinessLogic.Awards.DividendEquivalentConfiguration>
                    {
                        new EM.BusinessLogic.Awards.DividendEquivalentConfiguration
                        {
                            AwardType = AwardType.CPSU,
                            DividendEquivalentType = DividendEquivalentType.NA,
                            DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule
                        },
                        new EM.BusinessLogic.Awards.DividendEquivalentConfiguration
                        {
                            AwardType = AwardType.CRSU,
                            DividendEquivalentType = DividendEquivalentType.NA,
                            DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule
                        },
                        new EM.BusinessLogic.Awards.DividendEquivalentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            DividendEquivalentType = DividendEquivalentType.NA,
                            DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule
                        },
                        new EM.BusinessLogic.Awards.DividendEquivalentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            DividendEquivalentType = DividendEquivalentType.NA,
                            DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule
                        }
                    },
                EffectiveDate = new DateTime(2014, 10, 10),
                ExercisePaymentShareElections =
                    new System.Collections.Generic.List
                        <EM.BusinessLogic.Plans.ExercisePaymentShareElectionConfiguration>
                    {
                        new EM.BusinessLogic.Plans.ExercisePaymentShareElectionConfiguration
                        {
                            AllowedGrantPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.AwardPaymentMethod>
                                {
                                },
                            AllowedShareElectionMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.ShareElectionMethod>
                                {
                                },
                            AllowedTaxPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                    TaxPaymentMethod.PayrollWithholding
                                },
                            AwardType = AwardType.CSAR
                        },
                        new EM.BusinessLogic.Plans.ExercisePaymentShareElectionConfiguration
                        {
                            AllowedGrantPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.AwardPaymentMethod>
                                {
                                    AwardPaymentMethod.CashCheck
                                },
                            AllowedShareElectionMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.ShareElectionMethod>
                                {
                                },
                            AllowedTaxPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                },
                            AwardType = AwardType.ISO
                        },
                        new EM.BusinessLogic.Plans.ExercisePaymentShareElectionConfiguration
                        {
                            AllowedGrantPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.AwardPaymentMethod>
                                {
                                    AwardPaymentMethod.CashCheck,
                                    AwardPaymentMethod.SellToCover,
                                    AwardPaymentMethod.StockSwap,
                                    AwardPaymentMethod.WithholdToCover
                                },
                            AllowedShareElectionMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.ShareElectionMethod>
                                {
                                    ShareElectionMethod.SellAll,
                                    ShareElectionMethod.SellRemaining
                                },
                            AllowedTaxPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                    TaxPaymentMethod.CashCheck,
                                    TaxPaymentMethod.SellToCover,
                                    TaxPaymentMethod.StockSwap,
                                    TaxPaymentMethod.WithholdToCover
                                },
                            AwardType = AwardType.NQSO
                        },
                        new EM.BusinessLogic.Plans.ExercisePaymentShareElectionConfiguration
                        {
                            AllowedGrantPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.AwardPaymentMethod>
                                {
                                    AwardPaymentMethod.CashCheck,
                                    AwardPaymentMethod.SellToCover,
                                    AwardPaymentMethod.StockSwap,
                                    AwardPaymentMethod.WithholdToCover
                                },
                            AllowedShareElectionMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.ShareElectionMethod>
                                {
                                    ShareElectionMethod.SellAll,
                                    ShareElectionMethod.SellRemaining
                                },
                            AllowedTaxPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                    TaxPaymentMethod.CashCheck,
                                    TaxPaymentMethod.SellToCover,
                                    TaxPaymentMethod.StockSwap,
                                    TaxPaymentMethod.WithholdToCover
                                },
                            AwardType = AwardType.PNQ
                        },
                        new EM.BusinessLogic.Plans.ExercisePaymentShareElectionConfiguration
                        {
                            AllowedGrantPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.AwardPaymentMethod>
                                {
                                },
                            AllowedShareElectionMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Awards.Enums.ShareElectionMethod>
                                {
                                },
                            AllowedTaxPaymentMethods =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                    TaxPaymentMethod.CashCheck
                                },
                            AwardType = AwardType.SSAR
                        }
                    },
                FairMarketValueDefinitions =
                    new System.Collections.Generic.List<EM.BusinessLogic.Plans.FairMarketValueDefinition>
                    {
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.Options,
                                ValueType = "Grant Price"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.Options,
                                ValueType = "Payment Shares for Withhold to Cover and Stock Swap"
                            },
                            PriceDay = PriceDay.TransactionDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Average,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.Options,
                                ValueType = "SAR Appreciation"
                            },
                            PriceDay = PriceDay.TransactionDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.Options,
                                ValueType = "Taxable Compensation"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.RestrictedStock,
                                ValueType = "Grant Date FMV"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.RestrictedStock,
                                ValueType = "Tax Payment Shares"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.RestrictedStock,
                                ValueType = "Taxable Compensation"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.RestrictedStock,
                                ValueType = "CRSU Gross Cash Value"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.RestrictedStock,
                                ValueType = "CPSU Gross Cash Value"
                            },
                            PriceDay = PriceDay.PriorDay
                        },
                        new EM.BusinessLogic.Plans.FairMarketValueDefinition
                        {
                            Basis = FMVBasis.Close,
                            ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior, FairMarketValueType = new EM.BusinessLogic.Plans.FairMarketValueType
                            {
                                FairMarketValueCategory = FairMarketValueCategory.Proxy,
                                ValueType = "Executive Compensation Disclosure Transaction Gain Price"
                            },
                            PriceDay = PriceDay.TransactionDay
                        }
                    },
                GrantDateMarketPriceType = GrantDateMarketPriceType.PriorDayMarketPrice,
                GrantLifeModel = GrantLifeModel.SingleLife,
                GrantNamingRules = new System.Collections.Generic.List<EM.BusinessLogic.Plans.GrantNamingRule>
                {
                    new EM.BusinessLogic.Plans.GrantNamingRule
                    {
                        AwardType = AwardType.CSAR,
                        NextNumber = 0,
                        Prefix = "",
                        Suffix = ""
                    },
                    new EM.BusinessLogic.Plans.GrantNamingRule
                    {
                        AwardType = AwardType.ISO,
                        NextNumber = 0,
                        Prefix = "",
                        Suffix = ""
                    },
                    new EM.BusinessLogic.Plans.GrantNamingRule
                    {
                        AwardType = AwardType.NQSO,
                        NextNumber = 0,
                        Prefix = "",
                        Suffix = ""
                    },
                    new EM.BusinessLogic.Plans.GrantNamingRule
                    {
                        AwardType = AwardType.PNQ,
                        NextNumber = 0,
                        Prefix = "",
                        Suffix = ""
                    },
                    new EM.BusinessLogic.Plans.GrantNamingRule
                    {
                        AwardType = AwardType.SSAR,
                        NextNumber = 0,
                        Prefix = "",
                        Suffix = ""
                    }
                },
                GrantNumberLevel = GrantNumberLevel.Plan,
                GrantNumberPrefixLevel = GrantNumberLevel.OptionType,
                GrantNumberSuffixLevel = GrantNumberLevel.OptionType,
                Id = 72664,
                ParticipateInEarnings = true,
                PlanExpirationYears = 2030,
                PlanLevelGrantPrefix = "",
                PlanLevelNextGrantNumber = 1004,
                PlanName = "RSA Reg",
                PlanProvisions = new System.Collections.Generic.List<EM.BusinessLogic.Plans.PlanProvision>
                {
                    new EM.BusinessLogic.Plans.PlanProvision
                    {
                        AllowEarlyExercise = false,
                        AwardType = AwardType.CSAR,
                        ExpirationDays = 0,
                        ExpirationMonths = 0,
                        ExpirationYears = 10,
                        RequireExerciseApproval = false
                    },
                    new EM.BusinessLogic.Plans.PlanProvision
                    {
                        AllowEarlyExercise = false,
                        AwardType = AwardType.ISO,
                        ExpirationDays = 0,
                        ExpirationMonths = 0,
                        ExpirationYears = 10,
                        RequireExerciseApproval = false
                    },
                    new EM.BusinessLogic.Plans.PlanProvision
                    {
                        AllowEarlyExercise = false,
                        AwardType = AwardType.NQSO,
                        ExpirationDays = 0,
                        ExpirationMonths = 0,
                        ExpirationYears = 10,
                        RequireExerciseApproval = false
                    },
                    new EM.BusinessLogic.Plans.PlanProvision
                    {
                        AllowEarlyExercise = false,
                        AwardType = AwardType.PNQ,
                        ExpirationDays = 0,
                        ExpirationMonths = 0,
                        ExpirationYears = 10,
                        RequireExerciseApproval = false
                    },
                    new EM.BusinessLogic.Plans.PlanProvision
                    {
                        AllowEarlyExercise = false,
                        AwardType = AwardType.SSAR,
                        ExpirationDays = 0,
                        ExpirationMonths = 0,
                        ExpirationYears = 10,
                        RequireExerciseApproval = false
                    }
                },
                PlanlevelGrantSuffix = "",
                PostAdoptionExpenseAllocationNonPerformanceAwards = ExpenseAllocation.StraightLine,
                PostAdoptionExpenseAllocationPerformanceAwards = ExpenseAllocation.StraightLine,
                PreAdoptionExpenseAllocation = ExpenseAllocation.StraightLine,
                PricingModel = PricingModel.BlackScholesModel, ReleaseTerm = new EM.BusinessLogic.Plans.ReleaseTerm
                {
                    ReleaseDate = new DateTime(1900, 1, 1),
                    ReleaseTermType = ReleaseTermType.OnTermination,
                    ReleaseYears = 0
                },
                ReserveShares = new List<ReserveShares>
                {
                    new ReserveShares
                    {
                        AsOfDate = new DateTime(2016, 2, 2),
                        Comment = "test",
                        Shares = 1000000
                    }
                },
                ReserveSharesParameters =
                    new System.Collections.Generic.List<EM.BusinessLogic.Plans.ReserveSharesParameter>
                    {
                        new EM.BusinessLogic.Plans.ReserveSharesParameter
                        {
                            ApplyMaximumPerformanceFactor = false,
                            AsOfDate = new DateTime(2016, 2, 2),
                            AwardType = AwardType.NQSO,
                            Id = 44790,
                            ReserveFactor = 5m,
                            ReturnPerformanceCancellations = false,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.ReserveSharesParameter
                        {
                            ApplyMaximumPerformanceFactor = false,
                            AsOfDate = new DateTime(2015, 8, 8),
                            AwardType = AwardType.RSP,
                            Id = 44791,
                            ReserveFactor = 3m,
                            ReturnPerformanceCancellations = false,
                            RoundingRule = RoundingRule.Standard54
                        },
                        new EM.BusinessLogic.Plans.ReserveSharesParameter
                        {
                            ApplyMaximumPerformanceFactor = true,
                            AsOfDate = new DateTime(2019, 1, 1),
                            AwardType = AwardType.PNQ,
                            Id = 44792,
                            ReserveFactor = 56m,
                            ReturnPerformanceCancellations = true,
                            RoundingRule = RoundingRule.Down
                        }
                    },
                RoundingRuleDefinitions =
                    new System.Collections.Generic.List<EM.BusinessLogic.Plans.RoundingRuleDefinition>
                    {
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Restricted Awards Tax Payment: Withhold to Cover",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.ShareCalculation,
                            RoundingPurpose = "Performance - Cancelled Shares",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.ShareCalculation,
                            RoundingPurpose = "Performance - Incremental Shares",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.ShareCalculation,
                            RoundingPurpose = "Dividend Equivalent Shares",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Option Grant Price Payment:  Withhold to Cover",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Option/SARs Tax Payment: Withhold to Cover",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Option Grant Price Payment: Stock Swap",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Option Tax Payment:  Stock Swap",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.ShareCalculation,
                            RoundingPurpose = "SAR Appreciation Shares",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Handling of DOWN Exercise Residual Amounts",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.SharePayment,
                            RoundingPurpose = "Handling of UP Exercise Residual Amounts",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Up
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.ShareCalculation,
                            RoundingPurpose = "Performance Banking Model w/out Carry Forward",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        },
                        new EM.BusinessLogic.Plans.RoundingRuleDefinition
                        {
                            RoundingCategory = RoundingCategory.ShareCalculation,
                            RoundingPurpose = "Vesting",
                            RoundingResidualTreatment = RoundingResidualTreatment.Ignore,
                            RoundingRule = RoundingRule.Down
                        }
                    },
                Security = new EM.BusinessLogic.Securities.Security
                {
                    AdditionalConversionCostPerShare = 0m,
                    AuthorizedShares = new System.Collections.Generic.List<EM.BusinessLogic.Securities.AuthorizedShares>
                    {
                    },
                    BlackoutPeriods = new System.Collections.Generic.List<EM.BusinessLogic.Securities.BlackoutPeriod>
                    {
                    },
                    CertificatePrefix = "SPT",
                    ClientSecurityId = "SPTA",
                    ConversionPrice = 0m,
                    ConversionShares = 1m,
                    CurrentAuthorizedShares = 500000000m,
                    CurrentDividendAmount = 0m,
                    CurrentDividendRate = 0m,
                    DateCreated = new DateTime(2013, 12, 12),
                    GeneralBasis = GeneralBasis.Close,
                    GeneratedStockCertLink = false,
                    DefaultLongShareSecurity = false,
                    Id = 65635,
                    IncludeInBrokerInterface = false,
                    InterestRate = 0m,
                    NextCertificateNumber = 1120404,
                    OriginalPrice = 20m,
                    ParValue = 0.01m,
                    PrinicipalSum = 0m,
                    SecurityType = SecurityType.CommonStock,
                    SequenceNumber = 21,
                    Series = "", StockExchange = new EM.BusinessLogic.Securities.StockExchange
                    {
                        ExchangeId = null,
                        MarketCloseTime = new DateTime(1900, 1, 1),
                        MarketOpenTime = new DateTime(1900, 1, 1),
                        MarketTimeZone = null,
                        Name = "New York Stock Exchange",
                        XIExchangeId = "XNYS"
                    },
                    StockSplits = new System.Collections.Generic.List<EM.BusinessLogic.Securities.StockSplit>
                    {
                    },
                    TermMonths = 0,
                    TickerSymbol = "STWD",
                    TotalOutstandingShares = 218634131m,
                    TreasuryShares = 0m,
                    VolatilityRates =
                        new System.Collections.Generic.List
                            <EM.BusinessLogic.Accounting.ValuationAssumptions.VolatilityRate>
                        {
                        },
                    VotingRights = true
                },
                SequenceNumber = 1,
                StraightLineExpensingMethod = StraightLineExpensingMethod.GreaterOfPureOrModifiedSL,
                TaxPaymentConfigurations =
                    new System.Collections.Generic.List<EM.BusinessLogic.Taxes.TaxPaymentConfiguration>
                    {
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSA,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSA, PSS, RSP 83(b) Election",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSS,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSA, PSS, RSP 83(b) Election",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.CPSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Cash Payout Performance Based",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.CRSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Cash Payout Time Based",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSA,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                    TaxPaymentMethod.SellToCover,
                                    TaxPaymentMethod.PayrollWithholding
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSP,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSS,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Vesting w/ Deferral",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Vesting w/ Deferral",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Deferred Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Deferred Release",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSU/ DSU -  Retirement Eligibility Date",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        },
                        new EM.BusinessLogic.Taxes.TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSU/ DSU - Vest w/Release after Retirement Eligibility Date",
                            TaxPaymentElectionChoices =
                                new System.Collections.Generic.List<EM.BusinessLogic.Taxes.Enums.TaxPaymentMethod>
                                {
                                }
                        }
                    },
                TerminationAccelerationYears = 0,
                TerminationConfigurations =
                    new System.Collections.Generic.List<EM.BusinessLogic.Plans.AwardTerminationConfiguration>
                    {
                        new EM.BusinessLogic.Plans.AwardTerminationConfiguration
                        {
                            AwardType = AwardType.CSAR,
                            TerminationConfigurations =
                                new System.Collections.Generic.List<EM.BusinessLogic.Plans.TerminationConfiguration>
                                {
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.ForCause
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Voluntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Involuntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Death
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Disability
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Retirement
                                    }
                                }
                        },
                        new EM.BusinessLogic.Plans.AwardTerminationConfiguration
                        {
                            AwardType = AwardType.ISO,
                            TerminationConfigurations =
                                new System.Collections.Generic.List<EM.BusinessLogic.Plans.TerminationConfiguration>
                                {
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.ForCause
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Voluntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Involuntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Death
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Disability
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Retirement
                                    }
                                }
                        },
                        new EM.BusinessLogic.Plans.AwardTerminationConfiguration
                        {
                            AwardType = AwardType.NQSO,
                            TerminationConfigurations =
                                new System.Collections.Generic.List<EM.BusinessLogic.Plans.TerminationConfiguration>
                                {
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.ForCause
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Voluntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Involuntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Death
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Disability
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Retirement
                                    }
                                }
                        },
                        new EM.BusinessLogic.Plans.AwardTerminationConfiguration
                        {
                            AwardType = AwardType.PNQ,
                            TerminationConfigurations =
                                new System.Collections.Generic.List<EM.BusinessLogic.Plans.TerminationConfiguration>
                                {
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.ForCause
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Voluntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Involuntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Death
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Disability
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Retirement
                                    }
                                }
                        },
                        new EM.BusinessLogic.Plans.AwardTerminationConfiguration
                        {
                            AwardType = AwardType.SSAR,
                            TerminationConfigurations =
                                new System.Collections.Generic.List<EM.BusinessLogic.Plans.TerminationConfiguration>
                                {
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.ForCause
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Voluntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Involuntary
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Death
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Disability
                                    },
                                    new EM.BusinessLogic.Plans.TerminationConfiguration
                                    {
                                        TerminationAction = TerminationAction.Forfeit,
                                        TerminationExercisePeriod = TerminationExercisePeriod.Months,
                                        TerminationExercisePeriodUnits = 0,
                                        TerminationType = TerminationType.Retirement
                                    }
                                }
                        }
                    },
                TerminationShouldAccelerateVesting = false,
                UseDividendsInPricing = false,
                UseSalePriceToCalcTaxableCompForSellAll = false,
                UseSalePriceToCalcTaxableCompForSellToCover = false,
                VolatilityLookbackYears = 0,
                WhenToApplyDefaultRSTaxPaymentMethod = RSTaxPaymentMethodTiming.TimeOfGrant
            };

            return plan;
        }
        
    }
}
