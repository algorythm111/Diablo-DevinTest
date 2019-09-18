using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core.Extensions;
using EM.Utilities.Extensions;

namespace EM.Tests.Core.Factory
{
    public static class PlanFactory
    {
        public static StockIncentivePlan CreateStockIncentivePlan(int companyId, int securityId, string name = null)
        {
            var plan = new StockIncentivePlan();
            plan.CompanyId = companyId;

            // General Tab
            plan.Security = new Security() { Id = securityId };
            plan.PlanName = name ?? StaticRandom.GetString();
            plan.EffectiveDate = new DateTime(2001, 1, 1);
            plan.PlanExpirationYears = 90;
            plan.ApprovedByShareholders = false;
            plan.DefaultGrantActionSetup = GrantActionSetup.AcceptanceRequired;
            plan.ReserveShares = new List<ReserveShares> { new ReserveShares { Shares = 1000000, AsOfDate = new DateTime(2001, 1, 1), Comment = "" } };//
            plan.GrantNumberLevel = GrantNumberLevel.Plan;
            plan.GrantNumberPrefixLevel = GrantNumberLevel.Plan;
            plan.GrantNumberSuffixLevel = GrantNumberLevel.Plan;
            plan.PlanLevelGrantPrefix = "";// this prefix have to be. at least empty
            plan.PlanLevelNextGrantNumber = 50;//            
            plan.PlanlevelGrantSuffix = "";// this suffix have to be. at least empty

            var planProvisions = new PlanProvision[]
            {
                PlanProvision(AwardType.CSAR, 10, 0, 0),
                PlanProvision(AwardType.ISO, 10, 0, 0),
                PlanProvision(AwardType.NQSO, 10, 0, 0),
                PlanProvision(AwardType.PNQ, 10, 0, 0),
                PlanProvision(AwardType.SSAR, 10, 0, 0),
            };
            plan.PlanProvisions.AddRange(planProvisions);

            // Accounting Tab
            plan.GrantDateMarketPriceType = GrantDateMarketPriceType.PriorDayMarketPrice;
            plan.GrantLifeModel = GrantLifeModel.MultipleLife;
            plan.ComputeFairValueForPerformanceAwardsAsOf = ExpenseStartType.VestingStartDate;
            plan.CalculateVolatilityDynamically = false;
            plan.AmortizeExpenseAsOf = ExpenseStartType.GrantDate;
            plan.ParticipateInEarnings = false;
            plan.PostAdoptionExpenseAllocationNonPerformanceAwards = ExpenseAllocation.StraightLine;
            plan.PostAdoptionExpenseAllocationPerformanceAwards = ExpenseAllocation.Graded;
            plan.PreAdoptionExpenseAllocation = ExpenseAllocation.Graded;
            plan.PricingModel = PricingModel.FASBMinimumValueModel;
            plan.StraightLineExpensingMethod = StraightLineExpensingMethod.GreaterOfPureOrModifiedSL;
            plan.WhenToApplyDefaultRSTaxPaymentMethod = RSTaxPaymentMethodTiming.TimeOfTax;

            // FMV Tab
            plan.UseSalePriceToCalcTaxableCompForSellAll = true;
            plan.UseSalePriceToCalcTaxableCompForSellToCover = false;

            var fairMarketValueDefinitions = new FairMarketValueDefinition[] {
                FmvDefinition(FairMarketValueCategory.Options, "Grant Price"),
                FmvDefinition(FairMarketValueCategory.Options, "Payment Shares for Withhold to Cover and Stock Swap"),
                FmvDefinition(FairMarketValueCategory.Options, "SAR Appreciation"),
                FmvDefinition(FairMarketValueCategory.Options, "Taxable Compensation"),
                FmvDefinition(FairMarketValueCategory.RestrictedStock, "Grant Date FMV"),
                FmvDefinition(FairMarketValueCategory.RestrictedStock, "Tax Payment Shares"),
                FmvDefinition(FairMarketValueCategory.RestrictedStock, "Taxable Compensation"),
                FmvDefinition(FairMarketValueCategory.RestrictedStock, "CRSU Gross Cash Value"),
                FmvDefinition(FairMarketValueCategory.RestrictedStock, "CPSU Gross Cash Value"),
                FmvDefinition(FairMarketValueCategory.Proxy, "Executive Compensation Disclosure Transaction Gain Price")
            };
            plan.FairMarketValueDefinitions.AddRange(fairMarketValueDefinitions);

            // Rounding Tab
            var roundingRuleDefinitions = new RoundingRuleDefinition[]
            {
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Vesting"),
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Performance - Cancelled Shares"),
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Performance - Incremental Shares"),
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Performance Banking Model w/out Carry Forward"),
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Dividend Equivalent Shares"),
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Down, "SAR Appreciation Shares"),
                GetRoundingRuleDefinition(RoundingCategory.ShareCalculation, RoundingResidualTreatment.Ignore, RoundingRule.Standard54, "Taxable Events with Fractional Shares/Units/DEUs"),

                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Option Grant Price Payment:  Withhold to Cover"),
                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Option/SARs Tax Payment: Withhold to Cover"),
                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Option Grant Price Payment: Stock Swap"),
                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.Ignore, RoundingRule.Down, "Option Tax Payment:  Stock Swap"),
                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.Collect, RoundingRule.Down, "Handling of DOWN Exercise Residual Amounts"),
                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.PayOut, RoundingRule.Up, "Handling of UP Exercise Residual Amounts"),
                GetRoundingRuleDefinition(RoundingCategory.SharePayment, RoundingResidualTreatment.Collect, RoundingRule.Down, "Restricted Awards Tax Payment: Withhold to Cover"),
            };
            plan.RoundingRuleDefinitions.AddRange(roundingRuleDefinitions);

            // Dividend Equivalents
            var dividendEquivalentConfigurations = new DividendEquivalentConfiguration[]
            {
                new DividendEquivalentConfiguration() {AwardType = AwardType.RSU, DividendEquivalentType = DividendEquivalentType.NA, DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule},
                new DividendEquivalentConfiguration() {AwardType = AwardType.CRSU, DividendEquivalentType = DividendEquivalentType.NA, DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule},
                new DividendEquivalentConfiguration() {AwardType = AwardType.PSU, DividendEquivalentType = DividendEquivalentType.NA, DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule},
                new DividendEquivalentConfiguration() {AwardType = AwardType.CPSU, DividendEquivalentType = DividendEquivalentType.NA, DividendEquivalentVestingMethod = DividendEquivalentVestingMethod.EntireSchedule},
            };
            plan.DividendEquivalentConfigurations.AddRange(dividendEquivalentConfigurations);

            // Transactions Tab
            plan.ReleaseTerm.ReleaseDate = new DateTime(2019, 1, 1);
            plan.ReleaseTerm.ReleaseTermType = ReleaseTermType.Years;
            plan.ReleaseTerm.ReleaseYears = 5;

            // Termination Tab
            plan.TerminationAccelerationYears = 10;
            plan.TerminationShouldAccelerateVesting = false;
            plan.UseDividendsInPricing = false;

            var terminationConfigurations = new AwardTerminationConfiguration[]
            {
                AwardTerminationConfiguration(AwardType.CSAR),
                AwardTerminationConfiguration(AwardType.ISO),
                AwardTerminationConfiguration(AwardType.NQSO),
                AwardTerminationConfiguration(AwardType.PNQ),
                AwardTerminationConfiguration(AwardType.SSAR),
                AwardTerminationConfiguration(AwardType.RSA),
                AwardTerminationConfiguration(AwardType.CPSU),
                AwardTerminationConfiguration(AwardType.CRSU),
                AwardTerminationConfiguration(AwardType.RSP),
                AwardTerminationConfiguration(AwardType.PSS),
                AwardTerminationConfiguration(AwardType.PSU),
                AwardTerminationConfiguration(AwardType.RSU),
            };
            plan.TerminationConfigurations.AddRange(terminationConfigurations);


            plan.TaxPaymentConfigurations =
                new List<TaxPaymentConfiguration>
                {
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSA,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSA, PSS, RSP 83(b) Election",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSS,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSA, PSS, RSP 83(b) Election",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.CPSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "CPSU - Normal Vesting w/ Payout",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.CRSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "CRSU - Normal Vesting w/ Payout",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSA,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                    TaxPaymentMethod.SellToCover,
                                    TaxPaymentMethod.PayrollWithholding
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSP,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSS,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Normal Vesting w/ Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Vesting w/ Deferral",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Vesting w/ Deferral",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.PSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Deferred Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "Deferred Release",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSU/ DSU -  Retirement Eligibility Date",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        },
                        new TaxPaymentConfiguration
                        {
                            AwardType = AwardType.RSU,
                            CloseElectionDaysBeforeTaxEvent = 1,
                            DefaultTaxPaymentMethod = TaxPaymentMethod.Undefined,
                            DefaultTaxPaymentMethodDuringBlackout = TaxPaymentMethod.Undefined,
                            OpenElectionDaysBeforeTaxEvent = 1,
                            ParticipantTaxPaymentElectionPermitted = false,
                            TaxEvent = "RSU/ DSU - Vest w/Release after Retirement Eligibility Date",
                            TaxPaymentElectionChoices =
                                new List<TaxPaymentMethod>
                                {
                                }
                        }
                };

            return plan;
        }

        public static AwardTerminationConfiguration AwardTerminationConfiguration(AwardType awardType)
        {
            var term = new AwardTerminationConfiguration() { AwardType = awardType };

            var termConfigs = new TerminationConfiguration[] {
                TerminationConfiguration(TerminationType.ForCause),
                TerminationConfiguration(TerminationType.Voluntary),
                TerminationConfiguration(TerminationType.Involuntary),
                TerminationConfiguration(TerminationType.Death),
                TerminationConfiguration(TerminationType.Disability),
                TerminationConfiguration(TerminationType.Retirement),
            };
            term.TerminationConfigurations.AddRange(termConfigs);

            return term;
        }

        public static TerminationConfiguration TerminationConfiguration(TerminationType terminationType)
        {
            return new TerminationConfiguration()
            {
                TerminationAction = TerminationAction.Forfeit,
                TerminationExercisePeriod = TerminationExercisePeriod.Months,
                TerminationExercisePeriodUnits = 0,
                TerminationType = terminationType,
            };
        }

        public static PlanProvision PlanProvision(AwardType awardType, int years, int month, int days)
        {
            return new PlanProvision
            {
                AwardType = awardType,
                ExpirationYears = years,
                ExpirationMonths = month,
                ExpirationDays = days,
                AllowEarlyExercise = false,
                RequireExerciseApproval = false,
            };
        }

        private static RoundingRuleDefinition GetRoundingRuleDefinition(RoundingCategory roundingCategory, RoundingResidualTreatment roundingResidualTreatment, RoundingRule roundingRule, string roundingPurpose)
        {
            return new RoundingRuleDefinition()
            {
                RoundingCategory = roundingCategory,
                RoundingPurpose = roundingPurpose,
                RoundingResidualTreatment = roundingResidualTreatment,
                RoundingRule = roundingRule,
            };
        }

        public static FairMarketValueDefinition FmvDefinition(FairMarketValueCategory category, string valueType)
        {
            var definition = new FairMarketValueDefinition();
            definition.Basis = FMVBasis.Average;
            definition.PriceDay = PriceDay.PriorDay;
            definition.ExchangeClosedRule = ExchangeClosedRule.FirstBusinessDayPrior;
            definition.FairMarketValueType.FairMarketValueCategory = category;
            definition.FairMarketValueType.ValueType = valueType;
            return definition;
        }

        public static StockIncentivePlan AddAllPaymentMethods(this StockIncentivePlan plan, AwardType awardType)
        {
            var exercisePaymentShareElectionConfiguration = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = awardType
            };

            var AllowedGrantPaymentMethods = new[]
            {
                AwardPaymentMethod.PayrollWithholding,
                AwardPaymentMethod.WithholdToCover,
                AwardPaymentMethod.StockSwap,
                AwardPaymentMethod.SellToCover
            };

            var AllowedTaxPaymentMethods = new[]
            {
                TaxPaymentMethod.PayrollWithholding,
                TaxPaymentMethod.WithholdToCover,
                TaxPaymentMethod.StockSwap,
                TaxPaymentMethod.SellToCover,
            };

            var AllowedShareElectionMethods = new[]
            {
                ShareElectionMethod.SellAll,
                ShareElectionMethod.SellRemaining
            };

            exercisePaymentShareElectionConfiguration.AllowedGrantPaymentMethods.AddRange(AllowedGrantPaymentMethods);
            exercisePaymentShareElectionConfiguration.AllowedTaxPaymentMethods.AddRange(AllowedTaxPaymentMethods);
            exercisePaymentShareElectionConfiguration.AllowedShareElectionMethods.AddRange(AllowedShareElectionMethods);

            plan.ExercisePaymentShareElections.Add(exercisePaymentShareElectionConfiguration);
            return plan;
        }

        public static StockIncentivePlan AddAllExercisePaymentMethods(this StockIncentivePlan plan)
        {
            plan.ExercisePaymentShareElections = new List<ExercisePaymentShareElectionConfiguration>()
            {
                new ExercisePaymentShareElectionConfiguration()
                {
                    AwardType = AwardType.NQSO,
                    AllowedGrantPaymentMethods = new List<AwardPaymentMethod>()
                    {
                        AwardPaymentMethod.CashCheck,
                        AwardPaymentMethod.FromAccount,
                        AwardPaymentMethod.PayrollWithholding,
                        AwardPaymentMethod.Loan,
                        AwardPaymentMethod.SellToCover,
                        AwardPaymentMethod.WithholdToCover,
                        AwardPaymentMethod.StockSwap,
                    },
                    AllowedTaxPaymentMethods = new List<TaxPaymentMethod>()
                    {
                        TaxPaymentMethod.CashCheck,
                        TaxPaymentMethod.FromAccount,
                        TaxPaymentMethod.PayrollWithholding,
                        TaxPaymentMethod.Loan,
                        TaxPaymentMethod.SellToCover,
                        TaxPaymentMethod.WithholdToCover,
                        TaxPaymentMethod.StockSwap,
                    },
                    AllowedShareElectionMethods = new List<ShareElectionMethod>()
                    {
                        ShareElectionMethod.SellAll,
                        ShareElectionMethod.SellRemaining
                    }
                },

                new ExercisePaymentShareElectionConfiguration()
                {
                    AwardType = AwardType.ISO,
                    AllowedGrantPaymentMethods = new List<AwardPaymentMethod>()
                    {
                        AwardPaymentMethod.CashCheck,
                        AwardPaymentMethod.FromAccount,
                        AwardPaymentMethod.PayrollWithholding,
                        AwardPaymentMethod.Loan,
                        AwardPaymentMethod.SellToCover,
                        AwardPaymentMethod.WithholdToCover,
                        AwardPaymentMethod.StockSwap,
                    },
                    AllowedTaxPaymentMethods = new List<TaxPaymentMethod>()
                    {
                        TaxPaymentMethod.CashCheck,
                        TaxPaymentMethod.FromAccount,
                        TaxPaymentMethod.PayrollWithholding,
                        TaxPaymentMethod.Loan,
                        TaxPaymentMethod.SellToCover,
                        TaxPaymentMethod.WithholdToCover,
                        TaxPaymentMethod.StockSwap,
                    },
                    AllowedShareElectionMethods = new List<ShareElectionMethod>()
                    {
                        ShareElectionMethod.SellAll,
                        ShareElectionMethod.SellRemaining
                    }
                },
                new ExercisePaymentShareElectionConfiguration()
                {
                    AwardType = AwardType.SSAR,
                    AllowedTaxPaymentMethods = new List<TaxPaymentMethod>()
                    {
                        TaxPaymentMethod.CashCheck,
                        TaxPaymentMethod.FromAccount,
                        TaxPaymentMethod.PayrollWithholding,
                        TaxPaymentMethod.Loan,
                        TaxPaymentMethod.SellToCover,
                        TaxPaymentMethod.WithholdToCover,
                    },
                    AllowedShareElectionMethods = new List<ShareElectionMethod>()
                    {
                        ShareElectionMethod.SellAll,
                        ShareElectionMethod.SellRemaining
                    }
                },
                new ExercisePaymentShareElectionConfiguration()
                {
                    AwardType = AwardType.CSAR,
                    AllowedTaxPaymentMethods = new List<TaxPaymentMethod>()
                    {
                        TaxPaymentMethod.CashCheck,
                        TaxPaymentMethod.FromAccount,
                        TaxPaymentMethod.PayrollWithholding,
                        TaxPaymentMethod.Loan,
                    },
                },
            };
            return plan;
        }

        /// <summary>
        /// Equivalent UI action: Plan > Transactions > Tax Payment > select all checkboxes
        /// </summary>
        /// <param name="plan"></param>
        /// <returns></returns>
        public static StockIncentivePlan AddAllTaxPaymentMethods(this StockIncentivePlan plan)
        {
            var taxPayments = new List<Tuple<AwardType, string>>
            {
                new Tuple<AwardType, string>(AwardType.CPSU, "CPSU - Normal Vesting w/ Payout"),
                new Tuple<AwardType, string>(AwardType.CRSU, "CRSU - Normal Vesting w/ Payout"),
                new Tuple<AwardType, string>(AwardType.PSS, "Normal Vesting w/ Release"),
                new Tuple<AwardType, string>(AwardType.PSS, "RSA, PSS, RSP 83(b) Election"),
                new Tuple<AwardType, string>(AwardType.PSU, "Deferred Release"),
                new Tuple<AwardType, string>(AwardType.PSU, "Normal Vesting w/ Release"),
                new Tuple<AwardType, string>(AwardType.PSU, "Vesting w/ Deferral"),
                new Tuple<AwardType, string>(AwardType.RSA, "Normal Vesting w/ Release"),
                new Tuple<AwardType, string>(AwardType.RSA, "RSA, PSS, RSP 83(b) Election"),
                new Tuple<AwardType, string>(AwardType.RSP, "Normal Vesting w/ Release"),
                new Tuple<AwardType, string>(AwardType.RSU, "Deferred Release"),
                new Tuple<AwardType, string>(AwardType.RSU, "Normal Vesting w/ Release"),
                new Tuple<AwardType, string>(AwardType.RSU, "RSU/ DSU -  Retirement Eligibility Date"),
                new Tuple<AwardType, string>(AwardType.RSU, "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date"),
                new Tuple<AwardType, string>(AwardType.RSU, "RSU/ DSU - Vest w/Release after Retirement Eligibility Date"),
                new Tuple<AwardType, string>(AwardType.RSU, "Vesting w/ Deferral")
            };

            foreach (var kv in taxPayments)
            {
                var taxPaymentConfiguration = CreateTaxPaymentConfiguration(kv.Item1, kv.Item2);
                var c = FindTaxPaymentConfiguration(plan, (AwardType)kv.Item1, (string)kv.Item2);
                if (c != null)
                {
                    plan.TaxPaymentConfigurations.Remove(c);
                }

                plan.TaxPaymentConfigurations.Add(taxPaymentConfiguration);
            }

            return plan;
        }

        public static ExercisePaymentShareElectionConfiguration FindExercisePaymentShareElectionConfiguration(this StockIncentivePlan plan, AwardType awardType)
        {
            if (plan.ExercisePaymentShareElections == null)
                return null;

            return plan.ExercisePaymentShareElections.FirstOrDefault(e => e.AwardType == awardType);
        }

        public static IEnumerable<TaxPaymentConfiguration> FindTaxPaymentConfigurations(this StockIncentivePlan plan, AwardType awardType)
        {
            return plan.TaxPaymentConfigurations.Where(c => c.AwardType == awardType.StripPerformanceAwardType());
        }

        public static TaxPaymentConfiguration FindTaxPaymentConfiguration(this StockIncentivePlan plan, AwardType awardType, string transactionType)
        {
            return plan.TaxPaymentConfigurations.FirstOrDefault(c => c.AwardType == awardType.StripPerformanceAwardType() && c.TaxEvent == transactionType);
        }

        public static TaxPaymentConfiguration FindTaxPaymentConfiguration(this StockIncentivePlan plan, AwardType awardType, TransactionType transactionType)
        {
            return FindTaxPaymentConfiguration(plan, awardType, EnumExtensions.GetDescription(transactionType));
        }

        /// <summary>
        /// Equivalent UI action: Plan > Transactions > Exercise Payment + Share Elections > select all checkboxes
        /// </summary>
        /// <param name="plan"></param>
        public static void AddAllAllowedPaymentAndShareElectionMethods(this StockIncentivePlan plan)
        {
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.CashCheck);
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.FromAccount);
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.PayrollWithholding);
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.Loan);
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.SellToCover);
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.WithholdToCover);
            AddAllowedGrantPaymentMethod(plan, AwardType.NQSO, AwardPaymentMethod.StockSwap);

            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.CashCheck);
            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.FromAccount);
            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.PayrollWithholding);
            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.Loan);
            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.SellToCover);
            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.WithholdToCover);
            AddAllowedGrantPaymentMethod(plan, AwardType.ISO, AwardPaymentMethod.StockSwap);

            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.CashCheck);
            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.FromAccount);
            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.PayrollWithholding);
            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.Loan);
            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.SellToCover);
            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.WithholdToCover);
            AddAllowedTaxPaymentMethod(plan, AwardType.NQSO, TaxPaymentMethod.StockSwap);

            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.CashCheck);
            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.FromAccount);
            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.PayrollWithholding);
            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.Loan);
            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.SellToCover);
            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.WithholdToCover);
            AddAllowedTaxPaymentMethod(plan, AwardType.ISO, TaxPaymentMethod.StockSwap);

            AddAllowedTaxPaymentMethod(plan, AwardType.SSAR, TaxPaymentMethod.CashCheck);
            AddAllowedTaxPaymentMethod(plan, AwardType.SSAR, TaxPaymentMethod.FromAccount);
            AddAllowedTaxPaymentMethod(plan, AwardType.SSAR, TaxPaymentMethod.PayrollWithholding);
            AddAllowedTaxPaymentMethod(plan, AwardType.SSAR, TaxPaymentMethod.Loan);
            AddAllowedTaxPaymentMethod(plan, AwardType.SSAR, TaxPaymentMethod.SellToCover);
            AddAllowedTaxPaymentMethod(plan, AwardType.SSAR, TaxPaymentMethod.WithholdToCover);

            AddAllowedTaxPaymentMethod(plan, AwardType.CSAR, TaxPaymentMethod.CashCheck);
            AddAllowedTaxPaymentMethod(plan, AwardType.CSAR, TaxPaymentMethod.FromAccount);
            AddAllowedTaxPaymentMethod(plan, AwardType.CSAR, TaxPaymentMethod.PayrollWithholding);
            AddAllowedTaxPaymentMethod(plan, AwardType.CSAR, TaxPaymentMethod.Loan);

            AddAllowedShareElectionMethod(plan, AwardType.NQSO, ShareElectionMethod.SellAll);
            AddAllowedShareElectionMethod(plan, AwardType.NQSO, ShareElectionMethod.SellRemaining);

            AddAllowedShareElectionMethod(plan, AwardType.ISO, ShareElectionMethod.SellAll);
            AddAllowedShareElectionMethod(plan, AwardType.ISO, ShareElectionMethod.SellRemaining);

            AddAllowedShareElectionMethod(plan, AwardType.SSAR, ShareElectionMethod.SellAll);
            AddAllowedShareElectionMethod(plan, AwardType.SSAR, ShareElectionMethod.SellRemaining);
        }

        public static void AddAllowedGrantPaymentMethod(this StockIncentivePlan plan, AwardType awardType, AwardPaymentMethod awardPaymentMethod)
        {
            var election = GetOrCreateExercisePaymentShareElectionConfiguration(plan, awardType);
            if (!election.AllowedGrantPaymentMethods.Contains(awardPaymentMethod))
                election.AllowedGrantPaymentMethods.Add(awardPaymentMethod);
        }

        public static void AddAllowedTaxPaymentMethod(this StockIncentivePlan plan, AwardType awardType, TaxPaymentMethod taxPaymentMethod)
        {
            var election = GetOrCreateExercisePaymentShareElectionConfiguration(plan, awardType);
            if (!election.AllowedTaxPaymentMethods.Contains(taxPaymentMethod))
                election.AllowedTaxPaymentMethods.Add(taxPaymentMethod);
        }

        public static void AddAllowedShareElectionMethod(this StockIncentivePlan plan, AwardType awardType, ShareElectionMethod shareElectionMethod)
        {
            var election = GetOrCreateExercisePaymentShareElectionConfiguration(plan, awardType);
            if (!election.AllowedShareElectionMethods.Contains(shareElectionMethod))
                election.AllowedShareElectionMethods.Add(shareElectionMethod);
        }

        public static void SetDividendEquivalentConfiguration(this StockIncentivePlan plan, AwardType awardType, DividendEquivalentType deType, DividendEquivalentVestingMethod deVestingMethod)
        {
            var deConfiguration = plan.DividendEquivalentConfigurations.Find(c => c.AwardType == awardType);
            if (deConfiguration == null)
            {
                plan.DividendEquivalentConfigurations.Add(new DividendEquivalentConfiguration()
                {
                    AwardType = awardType,
                    DividendEquivalentType = deType,
                    DividendEquivalentVestingMethod = deVestingMethod,
                });
            }
            else
            {
                deConfiguration.DividendEquivalentType = deType;
                deConfiguration.DividendEquivalentVestingMethod = deVestingMethod;
            }
        }

        private static ExercisePaymentShareElectionConfiguration GetOrCreateExercisePaymentShareElectionConfiguration(
            StockIncentivePlan plan, AwardType awardType)
        {
            var election = FindExercisePaymentShareElectionConfiguration(plan, awardType);

            if (election == null)
            {
                if (plan.ExercisePaymentShareElections == null)
                    plan.ExercisePaymentShareElections = new List<ExercisePaymentShareElectionConfiguration>();
                election = new ExercisePaymentShareElectionConfiguration() { AwardType = awardType };
                plan.ExercisePaymentShareElections.Add(election);
            }

            return election;
        }

        private static TaxPaymentConfiguration CreateTaxPaymentConfiguration(AwardType awardType, string taxEvent, IEnumerable<TaxPaymentMethod> taxPaymentMethods)
        {
            var taxPaymentConfiguration = new TaxPaymentConfiguration()
            {
                AwardType = awardType,
                TaxEvent = taxEvent,
                ParticipantTaxPaymentElectionPermitted = false, // TODO change to true
                TaxPaymentElectionChoices = new List<TaxPaymentMethod>(),
                OpenElectionDaysBeforeTaxEvent = 1, // TODO change to 365
                CloseElectionDaysBeforeTaxEvent = 1,
            };
            taxPaymentConfiguration.TaxPaymentElectionChoices.AddRange(taxPaymentMethods);
            return taxPaymentConfiguration;
        }

        public static TaxPaymentConfiguration CreateTaxPaymentConfiguration(AwardType awardType, string taxEvent)
        {
            var taxEvents = new string[]
            {
                "CPSU - Normal Vesting w/ Payout",
                "CRSU - Normal Vesting w/ Payout",
                "RSA, PSS, RSP 83(b) Election",
                "Vesting w/ Deferral",
                "RSU/ DSU -  Retirement Eligibility Date",
                "RSU/ DSU - Vest w/Deferral after Retirement Eligibility Date",
                "RSU/ DSU - Vest w/Release after Retirement Eligibility Date",
                "Vesting w/ Deferral",
            };

            var taxPaymentMethod = new List<TaxPaymentMethod>()
            {
                TaxPaymentMethod.CashCheck,
                TaxPaymentMethod.FromAccount,
                TaxPaymentMethod.Loan,
                TaxPaymentMethod.PayrollWithholding,
                TaxPaymentMethod.SellToCover,
                TaxPaymentMethod.WithholdToCover,
            };

            if (taxEvents.Contains(taxEvent))
            {
                taxPaymentMethod.Remove(TaxPaymentMethod.SellToCover);
                taxPaymentMethod.Remove(TaxPaymentMethod.WithholdToCover);
            }

            return CreateTaxPaymentConfiguration(awardType, taxEvent, taxPaymentMethod);
        }

        public static void SetTerminationConfiguration(this StockIncentivePlan plan, AwardType awardType, TerminationType terminationType, TerminationAction terminationAction, TerminationExercisePeriod exercisePeriod = TerminationExercisePeriod.Days, int exercisePeriodUnits = 0)
        {
            var terminationConfiguration = plan.TerminationConfigurations
                .Single(t => t.AwardType == awardType.StripPerformanceAwardType())
                .TerminationConfigurations
                .Single(c => c.TerminationType == terminationType);

            terminationConfiguration.TerminationAction = terminationAction;
            terminationConfiguration.TerminationExercisePeriod = exercisePeriod;
            terminationConfiguration.TerminationExercisePeriodUnits = exercisePeriodUnits;
        }

        public static void SetTerminationConfigurationForAllReasons(this StockIncentivePlan plan, AwardType awardType, TerminationAction terminationAction, TerminationExercisePeriod exercisePeriod = TerminationExercisePeriod.Days, int exercisePeriodUnits = 0)
        {
            var terminationConfigurations = plan.TerminationConfigurations
                .Single(t => t.AwardType == awardType.StripPerformanceAwardType()).TerminationConfigurations;

            foreach (var terminationConfiguration in terminationConfigurations)
            {
                terminationConfiguration.TerminationAction = terminationAction;
                terminationConfiguration.TerminationExercisePeriod = exercisePeriod;
                terminationConfiguration.TerminationExercisePeriodUnits = exercisePeriodUnits;
            }
        }

        public static void SetTerminationConfigurationForAllGrantTypesAndAllReasons(this StockIncentivePlan plan, TerminationAction terminationAction, TerminationExercisePeriod exercisePeriod = TerminationExercisePeriod.Days, int exercisePeriodUnits = 0)
        {
            foreach (var terminationConfigurations in plan.TerminationConfigurations)
                foreach (var terminationConfiguration in terminationConfigurations.TerminationConfigurations)
                {
                    terminationConfiguration.TerminationAction = terminationAction;
                    terminationConfiguration.TerminationExercisePeriod = exercisePeriod;
                    terminationConfiguration.TerminationExercisePeriodUnits = exercisePeriodUnits;
                }
        }
    }
}
