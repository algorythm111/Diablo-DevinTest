using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Enums;
using System;

namespace EM.Entities.Helpers
{
    public class AccountingEnumTranslator
    {
        [Trace]
        public VolatilityCalculationFrequency TranslateVolatilityCalculationFrequency(string frequency)
        {
            if (frequency.ToUpper().Trim() == "D")
            {
                return VolatilityCalculationFrequency.Daily;
            }
            if (frequency.ToUpper().Trim() == "W2")
            {
                return VolatilityCalculationFrequency.Monday;
            }
            if (frequency.ToUpper().Trim() == "W3")
            {
                return VolatilityCalculationFrequency.Tuesday;
            }
            if (frequency.ToUpper().Trim() == "W4")
            {
                return VolatilityCalculationFrequency.Wednesday;
            }
            if (frequency.ToUpper().Trim() == "W5")
            {
                return VolatilityCalculationFrequency.Thursday;
            }
            if (frequency.ToUpper().Trim() == "W6")
            {
                return VolatilityCalculationFrequency.Friday;
            }
            throw new ArgumentException("Cannot translate " + frequency + " to a VolatilityCalulationFrequency enum");
        }

        [Trace]
        public string TranslateVolatilityCalculationFrequency(VolatilityCalculationFrequency frequency)
        {
            if (frequency == VolatilityCalculationFrequency.Daily)
            {
                return "D";
            }
            if (frequency == VolatilityCalculationFrequency.Monday)
            {
                return "W2";
            }
            if (frequency == VolatilityCalculationFrequency.Tuesday)
            {
                return "W3";
            }
            if (frequency == VolatilityCalculationFrequency.Wednesday)
            {
                return "W4";
            }
            if (frequency == VolatilityCalculationFrequency.Thursday)
            {
                return "W5";
            }
            if (frequency == VolatilityCalculationFrequency.Friday)
            {
                return "W6";
            }
            throw new ArgumentException("Could not translate the code to a string");
        }

        [Trace]
        public string TranslatePre123RForfeitureMethod(Pre123RForfeitureMethod? code)
        {
            if (code == Pre123RForfeitureMethod.Actual)
            {
                return "A";
            }
            if (code == Pre123RForfeitureMethod.Estimated)
            {
                return "E";
            }
            throw new ArgumentException("Could not translate the code to a string.");
        }

        [Trace]
        public Pre123RForfeitureMethod TranslatePre123RForfeitureMethod(string code)
        {
            if (code == "A")
            {
                return Pre123RForfeitureMethod.Actual;
            }
            if (code == "E")
            {
                return Pre123RForfeitureMethod.Estimated;
            }
            throw new ArgumentException("Could not find the enum for the corresponding string.");
        }

        [Trace]
        public string TranslateTransitionMethod(TransitionMethod? code)
        {
            if (code == TransitionMethod.ModifiedRetrospectiveApplication)
            {
                return "MRA";
            }
            if (code == TransitionMethod.ModifiedProspectiveApplication)
            {
                return "MPA";
            }
            if (code == TransitionMethod.ProspectiveApplication)
            {
                return "PA";
            }
            throw new ArgumentException("Could not find code for the corresponding enum.");
        }

        [Trace]
        public TransitionMethod TranslateTransitionMethod(string code)
        {
            if (code == "MRA")
            {
                return TransitionMethod.ModifiedRetrospectiveApplication;
            }
            if (code == "MPA")
            {
                return TransitionMethod.ModifiedProspectiveApplication;
            }
            if (code == "PA")
            {
                return TransitionMethod.ProspectiveApplication;
            }
            throw new ArgumentException("Could not find the enum for corresponding string");
        }

        [Trace]
        public string TranslateAdoptionExpenseMethod(PreAdoptionExpenseMethod? code)
        {
            if (code == PreAdoptionExpenseMethod.APB25)
            {
                return "APB";
            }
            if (code == PreAdoptionExpenseMethod.MinimumValue)
            {
                return "MIN";
            }
            throw new ArgumentException("Could not find the code for the corresponding enum.");
        }

        [Trace]
        public PreAdoptionExpenseMethod TranslateAdoptionExpenseMethod(string code)
        {
            if (code == "APB")
            {
                return PreAdoptionExpenseMethod.APB25;
            }
            if (code == "MIN")
            {
                return PreAdoptionExpenseMethod.MinimumValue;
            }
            throw new ArgumentException("Could not find the enum for corresponding string.");
        }

        [Trace]
        public string TranslateAPICPoolCalculationMethod(APICPoolCalculationMethod? code)
        {
            if (code == APICPoolCalculationMethod.Regular)
            {
                return "R";
            }
            if (code == APICPoolCalculationMethod.Alternative)
            {
                return "A";
            }
            throw new ArgumentException("Could not find the code for the corresponding enum.");
        }

        [Trace]
        public APICPoolCalculationMethod TranslateAPICPoolCalculationMethod(string code)
        {
            if (code == "R")
            {
                return APICPoolCalculationMethod.Regular;
            }
            if (code == "A")
            {
                return APICPoolCalculationMethod.Alternative;
            }
            throw new ArgumentException("Could not find the enum for corresponding string.");
        }

        [Trace]
        public string TranslateDTAReversalCalculation(DTAReversalCalculation? code)
        {
            if (code == DTAReversalCalculation.TaxRateAsOfPeriodEndDate)
            {
                return "P";
            }
            if (code == DTAReversalCalculation.TaxRateAsOfTransactionDate)
            {
                return "T";
            }
            throw new ArgumentException("Could not find the code for corresponding enum.");
        }

        [Trace]
        public DTAReversalCalculation TranslateDTAReversalCalculation(string code)
        {
            if (code == "P")
            {
                return DTAReversalCalculation.TaxRateAsOfPeriodEndDate;
            }
            if (code == "T")
            {
                return DTAReversalCalculation.TaxRateAsOfTransactionDate;
            }
            throw new ArgumentException("Could not find the enum for corresponding code.");
        }

        [Trace]
        public FiscalPeriodFrequency TranslateFiscalPeriodFrequency(string code)
        {
            if (code == "M")
            {
                return FiscalPeriodFrequency.Monthly;
            }
            if (code == "Q")
            {
                return FiscalPeriodFrequency.Quarterly;
            }
            if (code == "Y")
            {
                return FiscalPeriodFrequency.Yearly;
            }
            throw new ArgumentException("Could not find the enum for the corresponding code");
        }

        [Trace]
        public string TranslateFiscalPeriodFrequency(FiscalPeriodFrequency code)
        {
            if (code == FiscalPeriodFrequency.Monthly)
            {
                return "M";
            }
            if (code == FiscalPeriodFrequency.Quarterly)
            {
                return "Q";
            }
            if (code == FiscalPeriodFrequency.Yearly)
            {
                return "Y";
            }
            throw new ArgumentException("Could not find the code for the enum.");
        }

        [Trace]
        public string TranslatePerformanceFlagType(PerformanceFlagType code)
        {
            if (code == PerformanceFlagType.Probable) return "P";
            if (code == PerformanceFlagType.ReasonablyProbable) return "R";
            if (code == PerformanceFlagType.Improbable) return "I";
            throw new ArgumentException("Could not find the code for Performance Flag Enum");
        }

        [Trace]
        public PerformanceFlagType TranslatePerformanceFlagType(string code)
        {
            if (code == "P") return PerformanceFlagType.Probable;
            if (code == "R") return PerformanceFlagType.ReasonablyProbable;
            if (code == "I") return PerformanceFlagType.Improbable;
            throw new ArgumentException("Could not find the enum for performance flag code.");
        }

        [Trace]
        public string TranslateForfeitureMethod(ForfeitureMethod? code)
        {
            switch (code)
            {
                case ForfeitureMethod.Hyperbolic:
                    return "G";
                case ForfeitureMethod.HyperbolicByTranche:
                    return "T";
                case ForfeitureMethod.StaticCompounded:
                    return "S";
                case ForfeitureMethod.FlatEstimated:
                    return "F";
                case ForfeitureMethod.Actual:
                    return "A";
                default:
                    return "Y";
            }
        }

        [Trace]
        public ForfeitureMethod TranslateForfeitureMethod(string code)
        {
            switch (code)
            {
                case "G":
                    return ForfeitureMethod.Hyperbolic;
                case "T":
                    return ForfeitureMethod.HyperbolicByTranche;
                case "S":
                    return ForfeitureMethod.StaticCompounded;
                case "F":
                    return ForfeitureMethod.FlatEstimated;
                case "A":
                    return ForfeitureMethod.Actual;
                default:
                    return ForfeitureMethod.Blank;
            }
        }

        [Trace]
        public ForfeitureMethod TranslateForfeitureMethodFromDescription(string description)
        {
            switch (description)
            {
                case "Hyperbolic (Grant level)":
                    return ForfeitureMethod.Hyperbolic;
                case "Hyperbolic By Tranche":
                    return ForfeitureMethod.HyperbolicByTranche;
                case "Static compounded (Annualized)":
                    return ForfeitureMethod.StaticCompounded;
                case "Flat Estimated":
                    return ForfeitureMethod.FlatEstimated;
                case "Actual":
                    return ForfeitureMethod.Actual;
                default:
                    return ForfeitureMethod.Blank;
            }
        }
    }
}
