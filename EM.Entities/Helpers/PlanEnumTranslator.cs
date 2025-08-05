using System;
using System.Linq.Expressions;
using EM.BusinessLogic.Plans.Enums;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class PlanEnumTranslator
    {
        [Trace]
        public PricingModel TranslatePricingModel(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "M") return PricingModel.FASBMinimumValueModel;
                if (code.ToUpper().Trim() == "B") return PricingModel.BlackScholesModel;
            }

            throw new ArgumentException("Cannot translate " + code + " to a PricingModel enum");
        }

        [Trace]
        public string TranslatePricingModel(PricingModel code)
        {
            if (code == PricingModel.BlackScholesModel) return "B";
            if (code == PricingModel.FASBMinimumValueModel) return "M";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ExpenseAllocation TranslateExpenseAllocation(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "S") return ExpenseAllocation.StraightLine;
                if (code.ToUpper().Trim() == "G") return ExpenseAllocation.Graded;
            }

            throw new ArgumentException("Cannot translate " + code + " to a ExpenseAllocation enum");
        }

        [Trace]
        public string TranslateExpenseAllocation(ExpenseAllocation code)
        {
            if (code == ExpenseAllocation.StraightLine) return "S";
            if (code == ExpenseAllocation.Graded) return "G";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public GrantLifeModel TranslateGrantLifeModel(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "S") return GrantLifeModel.SingleLife;
                if (code.ToUpper().Trim() == "M") return GrantLifeModel.MultipleLife;
            }

            throw new ArgumentException("Cannot translate " + code + " to a GrantLifeModel enum");
        }

        [Trace]
        public string TranslateGrantLifeModel(GrantLifeModel code)
        {
            if (code == GrantLifeModel.SingleLife) return "S";
            if (code == GrantLifeModel.MultipleLife) return "M";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public StraightLineExpensingMethod TranslateStraightLineExpensingMethod(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "") return StraightLineExpensingMethod.Blank ;
                if (code.ToUpper().Trim() == "GREATER") return StraightLineExpensingMethod.GreaterOfPureOrModifiedSL;
                if (code.ToUpper().Trim() == "MSLISO422") return StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL;
                if (code.ToUpper().Trim() == "MSL") return StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine;
            }

            throw new ArgumentException("Cannot translate " + code + " to a StraightLineExpensingMethod enum");
        }

        [Trace]
        public string TranslateStraightLineExpensingMethod(StraightLineExpensingMethod code)
        {
            if (code == StraightLineExpensingMethod.Blank) return "";
            if (code == StraightLineExpensingMethod.GreaterOfPureOrModifiedSL) return "GREATER";
            if (code == StraightLineExpensingMethod.ISONQSplitAwardsUseModifiedSL) return "MSLISO422";
            if (code == StraightLineExpensingMethod.AllAwardsUseModifiedStraightLine) return "MSL";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public GrantNumberLevel TranslateGrantNumberLevel(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "P") return GrantNumberLevel.Plan;
                if (code.ToUpper().Trim() == "O") return GrantNumberLevel.OptionType;
            }

            throw new ArgumentException("Cannot translate " + code + " to a GrantNumberLevel enum");
        }

        [Trace]
        public string TranslateGrantNumberLevel(GrantNumberLevel code)
        {
            if (code == GrantNumberLevel.Plan) return "P";
            if (code == GrantNumberLevel.OptionType) return "O";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ExpenseStartType TranslateExpenseStartType(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "G") return ExpenseStartType.GrantDate;
                if (code.ToUpper().Trim() == "V") return ExpenseStartType.VestingStartDate;
            }

            throw new ArgumentException("Cannot translate " + code + " to a ExpenseStartType enum");
        }

        [Trace]
        public string TranslateExpenseStartType(ExpenseStartType code)
        {
            if (code == ExpenseStartType.GrantDate) return "G";
            if (code == ExpenseStartType.VestingStartDate) return "V";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public GrantDateMarketPriceType TranslateGrantDateMarketPriceType(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "C") return GrantDateMarketPriceType.GrantDayMarketPrice;
                if (code.ToUpper().Trim() == "P") return GrantDateMarketPriceType.PriorDayMarketPrice;
            }

            throw new ArgumentException("Cannot translate " + code + " to a GrantDateMarketPriceType enum");
        }

        [Trace]
        public string TranslateGrantDateMarketPriceType(GrantDateMarketPriceType code)
        {
            if (code == GrantDateMarketPriceType.GrantDayMarketPrice) return "C";
            if (code == GrantDateMarketPriceType.PriorDayMarketPrice) return "P";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public GrantActionSetup TranslateGrantActionSetup(int code)
        {
            if (code == 0) return GrantActionSetup.None;
            if (code == 1) return GrantActionSetup.Acknowledgement;
            if (code == 2) return GrantActionSetup.AcceptanceRequested;
            if (code == 3) return GrantActionSetup.AcceptanceRequired;
            throw new ArgumentException("Cannot translate " + code + " to a GrantActionSetup enum");
        }

        [Trace]
        public int TranslateGrantActionSetup(GrantActionSetup code)
        {
            if (code == GrantActionSetup.None) return 0;
            if (code == GrantActionSetup.Acknowledgement) return 1;
            if (code == GrantActionSetup.AcceptanceRequested) return 2;
            if (code == GrantActionSetup.AcceptanceRequired) return 3;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public RSTaxPaymentMethodTiming TranslateRSTaxPaymentMethodTiming(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "G") return RSTaxPaymentMethodTiming.TimeOfGrant;
                if (code.ToUpper().Trim() == "T") return RSTaxPaymentMethodTiming.TimeOfTax;
            }

            throw new ArgumentException("Cannot translate " + code + " to a RSTaxPaymentMethodTiming enum");
        }

        [Trace]
        public string TranslateRSTaxPaymentMethodTiming(RSTaxPaymentMethodTiming code)
        {
            if (code == RSTaxPaymentMethodTiming.TimeOfGrant) return "G";
            if (code == RSTaxPaymentMethodTiming.TimeOfTax) return "T";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ReleaseTermType TranslateReleaseTermType(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "Y") return ReleaseTermType.Years;
                if (code.ToUpper().Trim() == "D") return ReleaseTermType.OnDate;
                if (code.ToUpper().Trim() == "T") return ReleaseTermType.OnTermination;
            }

            throw new ArgumentException("Cannot translate " + code + " to a ReleaseTermType enum");
        }

        [Trace]
        public string TranslateReleaseTermType(ReleaseTermType code)
        {
            if (code == ReleaseTermType.Years) return "Y";
            if (code == ReleaseTermType.OnDate) return "D";
            if (code == ReleaseTermType.OnTermination) return "T";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public FairMarketValueCategory TranslateFairMarketValueCategory(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "O") return FairMarketValueCategory.Options;
                if (code.ToUpper().Trim() == "A") return FairMarketValueCategory.Special;
                if (code.ToUpper().Trim() == "P") return FairMarketValueCategory.Proxy;
                if (code.ToUpper().Trim() == "E") return FairMarketValueCategory.ESPP;
                if (code.ToUpper().Trim() == "R") return FairMarketValueCategory.RestrictedStock;
                if (code.ToUpper().Trim() == "I") return FairMarketValueCategory.ProfitInterest;
            }

            throw new ArgumentException("Cannot translate " + code + " to a FairMarketValueCategory enum");
        }

        [Trace]
        public string TranslateFairMarketValueCategory(FairMarketValueCategory code)
        {
            if (code == FairMarketValueCategory.Options) return "O";
            if (code == FairMarketValueCategory.Special) return "A";
            if (code == FairMarketValueCategory.Proxy) return "P";
            if (code == FairMarketValueCategory.ESPP) return "E";
            if (code == FairMarketValueCategory.RestrictedStock) return "R";
            if (code == FairMarketValueCategory.ProfitInterest) return "I";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public FMVBasis TranslateFMVBasis(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "A") return FMVBasis.Average;
                if (code.ToUpper().Trim() == "C") return FMVBasis.Close;
                if (code.ToUpper().Trim() == "S") return FMVBasis.Special;
            }

            throw new ArgumentException("Cannot translate " + code + " to a FMVBasis enum");
        }

        [Trace]
        public string TranslateFMVBasis(FMVBasis code)
        {
            if (code == FMVBasis.Average) return "A";
            if (code == FMVBasis.Close) return "C";
            if (code == FMVBasis.Special) return "S";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public ExchangeClosedRule TranslateExchangeClosedRule(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "P") return ExchangeClosedRule.FirstBusinessDayPrior;
                if (code.ToUpper().Trim() == "N") return ExchangeClosedRule.NextBusinessDayAfter;
            }

            throw new ArgumentException("Cannot translate " + code + " to a ExchangeClosedRule enum");
        }

        [Trace]
        public string TranslateExchangeClosedRule(ExchangeClosedRule code)
        {
            if (code == ExchangeClosedRule.FirstBusinessDayPrior) return "P";
            if (code == ExchangeClosedRule.NextBusinessDayAfter) return "N";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public PriceDay TranslatePriceDay(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "C") return PriceDay.TransactionDay;
                if (code.ToUpper().Trim() == "P") return PriceDay.PriorDay;
            }

            throw new ArgumentException("Cannot translate " + code + " to a PriceDay enum");
        }

        [Trace]
        public string TranslatePriceDay(PriceDay code)
        {
            if (code == PriceDay.TransactionDay) return "C";
            if (code == PriceDay.PriorDay) return "P";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public RoundingCategory TranslateRoundingCategory(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "C") return RoundingCategory.ShareCalculation;
                if (code.ToUpper().Trim() == "P") return RoundingCategory.SharePayment;
            }

            throw new ArgumentException("Cannot translate " + code + " to a RoundingCategory enum");
        }

        [Trace]
        public RoundingPurposeCodes TranslateRoundingPurposeCode(decimal code)
        {
            if (code != default)
            {
                return (RoundingPurposeCodes)Convert.ToInt32(code);
            }

            throw new ArgumentException("Cannot translate " + code + " to a RoundingPurposeCodes enum");
        }

        [Trace]
        public string TranslateRoundingCategory(RoundingCategory code)
        {
            if (code == RoundingCategory.ShareCalculation) return "C";
            if (code == RoundingCategory.SharePayment) return "P";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public RoundingRule TranslateRoundingRule(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "D") return RoundingRule.Down;
                if (code.ToUpper().Trim() == "DOWN") return RoundingRule.Down;
                if (code.ToUpper().Trim() == "FLOOR") return RoundingRule.Down;
                if (code.ToUpper().Trim() == "U") return RoundingRule.Up;
                if (code.ToUpper().Trim() == "UP") return RoundingRule.Up;
                if (code.ToUpper().Trim() == "CEIL") return RoundingRule.Up;
                if (code.ToUpper().Trim() == "FIVE4") return RoundingRule.Standard54;
                if (code.ToUpper().Trim() == "5") return RoundingRule.Standard54;
            }

            throw new ArgumentException("Cannot translate " + code + " to a RoundingRule enum");
        }

        public static Expression<Func<string, RoundingRule>> RoundingRuleSelector =
             code =>
                code.ToUpper().Equals("D") || code.ToUpper().Equals("DOWN") || code.ToUpper().Equals("FLOOR") ? RoundingRule.Down :
                code.ToUpper().Equals("U") || code.ToUpper().Equals("UP") || code.ToUpper().Equals("CEIL") ? RoundingRule.Up :
                RoundingRule.Standard54;

        [Trace]
        public string TranslateRoundingRule(RoundingRule code, string oracleTable)
        {
            if (oracleTable == "EMS_PLAN_RESERVE_FACTOR")
            {
                if (code == RoundingRule.Up) return "U";
                if (code == RoundingRule.Down) return "D";
                if (code == RoundingRule.Standard54) return "5";
            }

            if (oracleTable == "EMS_ROUNDING")
            {
                if (code == RoundingRule.Up) return "UP";
                if (code == RoundingRule.Down) return "DOWN";
                if (code == RoundingRule.Standard54) return "FIVE4";
            }

            if (oracleTable == "BS__EMS_STOCK_OPTION_PLAN" || oracleTable == "EMS_RS_AWARD" || oracleTable == "BS__EMS_SECURITY_SPLIT")
            {
                if (code == RoundingRule.Up) return "CEIL";
                if (code == RoundingRule.Down) return "FLOOR";
                if (code == RoundingRule.Standard54) return "FIVE4";
                return "";
            }

            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public RoundingResidualTreatment TranslateRoundingResidualTreatment(string code)
        {
            if (!String.IsNullOrEmpty(code) && code.Trim().Length > 0)
            {
                if (code.ToUpper().Trim().Substring(code.Trim().Length - 1, 1) == "C") return RoundingResidualTreatment.Collect;
                if (code.ToUpper().Trim().Substring(code.Trim().Length - 1, 1) == "I") return RoundingResidualTreatment.Ignore;
                if (code.ToUpper().Trim().Substring(code.Trim().Length - 1, 1) == "P") return RoundingResidualTreatment.PayOut;
                if (code.ToUpper().Trim().Substring(code.Trim().Length - 1, 1) == "T") return RoundingResidualTreatment.PlaceInTaxes;
            }

            throw new ArgumentException("Cannot translate " + code + " to a RoundingResidualTreatment enum");
        }

        [Trace]
        public string TranslateRoundingResidualTreatment(RoundingResidualTreatment code, RoundingRule rule, string oracleTable)
        {
            if (oracleTable == "EMS_ROUNDING")
            {
                if (code == RoundingResidualTreatment.Ignore && rule == RoundingRule.Down) return "DI";
                if (code == RoundingResidualTreatment.Ignore && rule == RoundingRule.Up) return "UI";

                if (code == RoundingResidualTreatment.Collect && rule == RoundingRule.Down) return "DC";
                if (code == RoundingResidualTreatment.Collect && rule == RoundingRule.Up) return "UC";

                if (code == RoundingResidualTreatment.PayOut && rule == RoundingRule.Down) return "DP";
                if (code == RoundingResidualTreatment.PayOut && rule == RoundingRule.Up) return "UP";

                if (code == RoundingResidualTreatment.PlaceInTaxes && rule == RoundingRule.Down) return "DT";
                if (code == RoundingResidualTreatment.PlaceInTaxes && rule == RoundingRule.Up) return "UT";

                return "";
            }

            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public static Expression<Func<string, TerminationAction>> TranslateTerminationAction()
        {
            return t =>
                t.ToUpper().Equals("A") ? TerminationAction.Accelerate :
                t.ToUpper().Equals("V") ? TerminationAction.ContinueVest :
                t.ToUpper().Equals("F") ? TerminationAction.Forfeit :
                t.ToUpper().Equals("P") ? TerminationAction.ProrateWithContinueVest :
                TerminationAction.Forfeit;
        }

        [Trace]
        public TerminationAction TranslateTerminationAction(string code)
        {
            if (!String.IsNullOrEmpty(code))
            {
                if (code.ToUpper().Trim() == "A") return TerminationAction.Accelerate;
                if (code.ToUpper().Trim() == "V") return TerminationAction.ContinueVest;
                if (code.ToUpper().Trim() == "F") return TerminationAction.Forfeit;
                if (code.ToUpper().Trim() == "P") return TerminationAction.ProrateWithContinueVest;
            }

            throw new ArgumentException("Cannot translate " + code + " to a TerminationAction enum");
        }

        [Trace]
        public string TranslateTerminationAction(TerminationAction code)
        {
            if (code == TerminationAction.Accelerate) return "A";
            if (code == TerminationAction.ContinueVest) return "V";
            if (code == TerminationAction.Forfeit) return "F";
            if (code == TerminationAction.ProrateWithContinueVest) return "P";
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        public TerminationType TranslateTerminationType(int code)
        {
            if (code == 1) return TerminationType.ForCause;
            if (code == 2) return TerminationType.Voluntary;
            if (code == 3) return TerminationType.Involuntary;
            if (code == 4) return TerminationType.Death;
            if (code == 5) return TerminationType.Disability;
            if (code == 459) return TerminationType.Retirement;
            throw new ArgumentException("Cannot translate " + code + " to a TerminationType enum");
        }

        [Trace]
        public int TranslateTerminationType(TerminationType code)
        {
            if (code == TerminationType.ForCause) return 1;
            if (code == TerminationType.Voluntary) return 2;
            if (code == TerminationType.Involuntary) return 3;
            if (code == TerminationType.Death) return 4;
            if (code == TerminationType.Disability) return 5;
            if (code == TerminationType.Retirement) return 459;
            throw new ArgumentException("Unsupported value for " + code);
        }

        [Trace]
        internal PiuDistributionMethod TranslatePiuDistributionMethod(string code)
        {
            if (code == "C") return PiuDistributionMethod.Cash;
            if (code == "S") return PiuDistributionMethod.Stock;
            if (code == "") return PiuDistributionMethod.Unspecified;
            throw new ArgumentException($"Could not translate {code} to {nameof(PiuDistributionMethod)}");
        }

        [Trace]
        internal string TranslatePiuDistributionMethod(PiuDistributionMethod method)
        {
            if (method == PiuDistributionMethod.Cash) return "C";
            if (method == PiuDistributionMethod.Stock) return "S";
            if (method == PiuDistributionMethod.Unspecified) return "";
            throw new ArgumentException($"Unsupported value for {nameof(PiuDistributionMethod)}: {method}");
        }

        [Trace]
        internal PiuVestingType TranslatePiuVestingType(string code)
        {
            if (code == "U" || code == string.Empty) return PiuVestingType.Unused;
            if (code == "T") return PiuVestingType.TimeBased;
            if (code == "P") return PiuVestingType.PerformanceBased;
            throw new ArgumentException($"Could not translate {code} to {nameof(PiuVestingType)}");
        }

        [Trace]
        internal string TranslatePiuVestingType(PiuVestingType vestingType)
        {
            if (vestingType == PiuVestingType.Unused) return "U";
            if (vestingType == PiuVestingType.PerformanceBased) return "P";
            if (vestingType == PiuVestingType.TimeBased) return "T";
            throw new ArgumentException($"Unsupported value for {nameof(PiuVestingType)}: {vestingType}");
        }

        [Trace]
        internal string TranslatePiuDistributionAccountingMethod(PiuDistributionAccountingMethod piuDistAccountingMethod)
        {
            if (piuDistAccountingMethod == PiuDistributionAccountingMethod.Variable) return "V";
            if (piuDistAccountingMethod == PiuDistributionAccountingMethod.Fixed) return "F";
            throw new ArgumentException($"Unsupported value for {nameof(PiuDistributionAccountingMethod)}: {piuDistAccountingMethod}");
        }

        [Trace]
        internal PiuDistributionAccountingMethod TranslatePiuDistributionAccountingMethod(string code)
        {
            if (code == "F") return PiuDistributionAccountingMethod.Fixed;
            if (code == "V") return PiuDistributionAccountingMethod.Variable;
            throw new ArgumentException($"Could not translate {code} to {nameof(PiuDistributionAccountingMethod)}");
        }

        [Trace]
        internal string TranslatePiuDistributionAccountingType(PiuDistributionAccountingType piuDistAccountingType)
        {
            if (piuDistAccountingType == PiuDistributionAccountingType.BlackScholesModel) return "B";
            if (piuDistAccountingType == PiuDistributionAccountingType.IntrinsicValueMethod) return "I";
            throw new ArgumentException($"Unsupported value for {nameof(PiuDistributionAccountingType)}: {piuDistAccountingType}");
        }

        [Trace]
        internal PiuDistributionAccountingType TranslatePiuDistributionAccountingType(string code)
        {
            if (code == "B") return PiuDistributionAccountingType.BlackScholesModel;
            if (code == "I") return PiuDistributionAccountingType.IntrinsicValueMethod;
            throw new ArgumentException($"Could not translate {code} to {nameof(PiuDistributionAccountingType)}");
        }

        /// <summary>
        /// Translates the TranchesProRate enum to the TranchesProRate code.
        /// </summary>
        /// <param name="tranchesProRate"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        [Trace]
        public static string TranslateTranchesProRate(TranchesProRate tranchesProRate)
        {
            switch (tranchesProRate)
            {
                case TranchesProRate.Future:
                    return "F";
                case TranchesProRate.Current:
                    return "C";
                case TranchesProRate.OnlyNextVestingDate:
                    return "N";
                case TranchesProRate.OnlyOutstanding:
                    return "O";
                case TranchesProRate.All:
                    return "A";
                default:
                    throw new ArgumentException($"Could not translate {tranchesProRate} to code");
            }
        }
        /// <summary>
        /// Translates the TranchesProRate code to the TranchesProRate enum.
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>

        [Trace]
        public static TranchesProRate TranslateTranchesProRate(string code)
        {
            switch (code)
            {
                case "F":
                    return TranchesProRate.Future;
                case "C":
                    return TranchesProRate.Current;
                case "N":
                    return TranchesProRate.OnlyNextVestingDate;
                case "O":
                    return TranchesProRate.OnlyOutstanding;
                case "A":
                    return TranchesProRate.All;
                default:
                    throw new ArgumentException($"Could not translate {code} to {nameof(TranchesProRate)}");
            }
        }

        /// <summary>
        /// Translates the ProrationType enum to the ProrationType code.
        /// </summary>
        /// <param name="prorationType"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>

        [Trace]
        public static string TranslateProrationType(ProrationType prorationType)
        {
            switch (prorationType)
            {
                case ProrationType.Constant:
                    return "C";
                case ProrationType.Linear:
                    return "L";
                default:
                    return "";
            }
        }
        /// <summary>
        /// Translates the ProrationType code to the ProrationType enum.
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>

        [Trace]
        public static ProrationType TranslateProrationType(string code)
        {
            switch (code)
            {
                case "C":
                    return ProrationType.Constant;
                case "L":
                    return ProrationType.Linear;
                default:
                    throw new ArgumentException($"Could not translate {code} to {nameof(ProrationType)}");
            }
        }
    }
}
