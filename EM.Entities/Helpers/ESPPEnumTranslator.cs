using EM.BusinessLogic.ESPP.Enums;
using System;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class ESPPEnumTranslator
    {
        //espp_plan.term_contrib_treatment
        [Transaction]
        public TerminationContributionTreatment TranslateTerminationContributionTreatment(string code)
        {
            if (code == "R") return TerminationContributionTreatment.Refund;
            if (code == "P") return TerminationContributionTreatment.Purchase;
            throw new ArgumentException("Cannot translate " + code + " to a TerminationContributionTreatment enum");
        }

        [Transaction]
        public string TranslateTerminationContributionTreatment(TerminationContributionTreatment? code)
        {
            if (code == TerminationContributionTreatment.Purchase) return "P";
            if (code == TerminationContributionTreatment.Refund) return "R";
            throw new ArgumentException("Cannot translate TerminationContributionTreatment enum to code.");
        }


        //espp_employee_enrollment.enrollmentstatus
        [Transaction]
        public ESPPEnrollmentStatus TranslateEsppEnrollmentStatus(string code)
        {
            if (code == "Y") return ESPPEnrollmentStatus.Enrolled;
            if (code == "N") return ESPPEnrollmentStatus.Unenrolled;
            if (code == "R") return ESPPEnrollmentStatus.RollForward;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPEnrollmentStatus enum");
        }

        [Transaction]
        public string TranslateEnrollmentStatus(ESPPEnrollmentStatus code)
        {
            if (code == ESPPEnrollmentStatus.Enrolled) return "Y";
            if (code == ESPPEnrollmentStatus.RollForward) return "R";
            if (code == ESPPEnrollmentStatus.Unenrolled) return "N";
            throw new ArgumentException("Cannot translate ESPPEnrollmentStatus enum to code.");
        }


        //espp_payroll_election.percentordollar
        [Transaction]
        public ElectionContributionMethod TranslateElectionContributionMethod(string code)
        {
            if (code == "%") return ElectionContributionMethod.Percentage;
            if (code == "$") return ElectionContributionMethod.Dollar;
            if (code == "L") return ElectionContributionMethod.LumpSum;
            return ElectionContributionMethod.None;
        }

        [Transaction]
        public string TranslateElectionContributionMethod(ElectionContributionMethod code)
        {
            if (code == ElectionContributionMethod.Dollar) return "$";
            if (code == ElectionContributionMethod.Percentage) return "%";
            if (code == ElectionContributionMethod.LumpSum) return "L";
            return string.Empty;
        }


        //espp_payroll_election.sysentrysource
        [Transaction]
        public ElectionSource TranslateElectionSource(string code)
        {
            if (code == "UPLD") return ElectionSource.Upload;
            if (code == "IMP") return ElectionSource.Importer;
            if (code == "UI") return ElectionSource.UserInterface;
            if (code == "RF") return ElectionSource.RollForward;
            if (code == "OE") return ElectionSource.OpenEnrollment;
            if (code == "RE") return ElectionSource.Reset;
            if (code == "UR") return ElectionSource.UndoReset;
            return ElectionSource.Unknown;
        }


        //espp_plan.accountingchoice
        [Transaction]
        public ESPPPlanAccounting TranslatePlanAccounting(string code)
        {
            if (code == "G") return ESPPPlanAccounting.GradedAmort;
            if (code == "PSL") return ESPPPlanAccounting.PureStraightLine;
            if (code == "MSL") return ESPPPlanAccounting.ModifiedStraightLine;
            throw new ArgumentException("Cannot translate " + code + " to a PlanAccounting enum");
        }

        [Transaction]
        public string TranslatePlanAccounting(ESPPPlanAccounting? code)
        {
            if (code == ESPPPlanAccounting.GradedAmort) return "G";
            if (code == ESPPPlanAccounting.PureStraightLine) return "PSL";
            if (code == ESPPPlanAccounting.ModifiedStraightLine) return "MSL";
            throw new ArgumentException("Cannot translate PlanAccounting enum to code.");
        }


        //espp_plan.blackscholescalctype
        [Transaction]
        public ESPPPlanBlackScholesCalcType TranslatePlanBlackScholesCalType(string code)
        {
            if (code == "A") return ESPPPlanBlackScholesCalcType.TypeA;
            if (code == "B") return ESPPPlanBlackScholesCalcType.TypeB;
            throw new ArgumentException("Cannot translate " + code + " to a PlanBlackScholesCalcType enum");
        }

        [Transaction]
        public string TranslatePlanBlackScholesCalType(ESPPPlanBlackScholesCalcType? code)
        {
            if (code == ESPPPlanBlackScholesCalcType.TypeA) return "A";
            if (code == ESPPPlanBlackScholesCalcType.TypeB) return "B";
            throw new ArgumentException("Cannot translate PlanBlackScholesCalcType enum to code.");
        }


        //espp_plan_fmv_definition.fmvbasis
        [Transaction]
        public ESPPPlanFMVBasis TranslatePlanFMVBasis(string code)
        {
            if (code == "A") return ESPPPlanFMVBasis.Average;
            if (code == "C") return ESPPPlanFMVBasis.Close;
            if (code == "S") return ESPPPlanFMVBasis.Special;
            throw new ArgumentException("Cannot translate " + code + " to a PlanFMVBasis enum");
        }
        
        [Transaction]
        public string TranslatePlanFMVBasis(ESPPPlanFMVBasis? code)
        {
            if (code == ESPPPlanFMVBasis.Average) return "A";
            if (code == ESPPPlanFMVBasis.Close) return "C";
            if (code == ESPPPlanFMVBasis.Special) return "S";
            throw new ArgumentException("Cannot translate PlanFMVBasis enum to code.");
        }


        //espp_plan_fmv_definition.fmvclosedmarketrule
        [Transaction]
        public ESPPPlanFMVClosedMarketRule TranslatePlanFMVClosedMarketRule(string code)
        {
            if (code == "P") return ESPPPlanFMVClosedMarketRule.FirstBusinessDayPrior;
            if (code == "N") return ESPPPlanFMVClosedMarketRule.NextBusinessDayAfter;
            throw new ArgumentException("Cannot translate " + code + " to a PlanFMVClosedMarketRule enum");
        }

        [Transaction]
        public string TranslatePlanFMVClosedMarketRule(ESPPPlanFMVClosedMarketRule? code)
        {
            if (code == ESPPPlanFMVClosedMarketRule.FirstBusinessDayPrior) return "P";
            if (code == ESPPPlanFMVClosedMarketRule.NextBusinessDayAfter) return "N";
            throw new ArgumentException("Cannot translate PlanFMVClosedMarketRule enum to code.");
        }


        //espp_plan_fmv_definition.fmvdayrule
        [Transaction]
        public ESPPPlanFMVDayRule TranslatePlanFMVDayRule(string code)
        {
            if (code == "C") return ESPPPlanFMVDayRule.TransactionDay;
            if (code == "P") return ESPPPlanFMVDayRule.PriorDay;
            throw new ArgumentException("Cannot translate " + code + " to a PlanFMVDayRule enum");
        }
        
        [Transaction]
        public string TranslatePlanFMVDayRule(ESPPPlanFMVDayRule? code)
        {
            if (code == ESPPPlanFMVDayRule.TransactionDay) return "C";
            if (code == ESPPPlanFMVDayRule.PriorDay) return "P";
            throw new ArgumentException("Cannot translate PlanFMVDayRule enum to code.");
        }


        //espp_plan_fmv_definition.fmvtype
        [Transaction]
        public ESPPPlanFMVDef TranslatePlanFMVDefinition(string code)
        {
            if (code == "EGRANTPRICE") return ESPPPlanFMVDef.GrantDateFMV;
            if (code == "PURCHASEDATE") return ESPPPlanFMVDef.PurchaseDateFMV;
            if (code == "BEGINOFPERIODS") return ESPPPlanFMVDef.BeginOPFMV;
            throw new ArgumentException("Cannot translate " + code + " to a PlanFMVBasis enum");
        }
        
        [Transaction]
        public string TranslatePlanFMVDefinition(ESPPPlanFMVDef? code)
        {
            if (code == ESPPPlanFMVDef.GrantDateFMV) return "EGRANTPRICE";
            if (code == ESPPPlanFMVDef.PurchaseDateFMV) return "PURCHASEDATE";
            if (code == ESPPPlanFMVDef.BeginOPFMV) return "BEGINOFPERIODS";
            throw new ArgumentException("Cannot translate PlanFMVDefinition enum to code.");
        }


        //espp_plan.fractionrefund, espp_plan.overlimitrefund
        [Transaction]
        public ESPPPlanPostPurchaseResidualHandling TranslatePlanPostPurchaseResidualHandling(string code)
        {
            if (code == "Y") return ESPPPlanPostPurchaseResidualHandling.Refund;
            if (code == "N") return ESPPPlanPostPurchaseResidualHandling.CarryForward;
            throw new ArgumentException("Cannot translate " + code + " to a PlanPostPurchaseResidualHandling enum");
        }
        
        [Transaction]
        public string TranslatePlanPostPurchaseResidualHandling(ESPPPlanPostPurchaseResidualHandling? code)
        {
            if (code == ESPPPlanPostPurchaseResidualHandling.Refund) return "Y";
            if (code == ESPPPlanPostPurchaseResidualHandling.CarryForward) return "N";
            throw new ArgumentException("Cannot translate PlanPostPurchaseResidualHandling enum to code.");
        }


        //espp_plan.pricebasiscode
        [Transaction]
        public ESPPPurchasePriceBasis TranslatePlanPurchasePriceBasis(string code)
        {
            if (code == "L") return ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV;
            if (code == "B") return ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV;
            if (code == "P") return ESPPPurchasePriceBasis.PurchaseDateFMV;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPPurchasePriceBasis enum");
        }

        [Transaction]
        public string TranslatePlanPurchasePriceBasis(ESPPPurchasePriceBasis? code)
        {
            if (code == ESPPPurchasePriceBasis.LowerOfGrantDateFMVorPurchaseDateFMV) return "L";
            if (code == ESPPPurchasePriceBasis.BeginningOfOfferingPeriodFMV) return "B";
            if (code == ESPPPurchasePriceBasis.PurchaseDateFMV) return "P";
            throw new ArgumentException("Cannot translate ESPPPurchasePriceBasis enum to code.");
        }


        //espp_eligibility.ExerciseTaxTreatment
        [Transaction]
        public ESPPEligibilityExerciseTaxTreatment TranslateEsppEligibilityExerciseTax(string code)
        {
            if (code == "Payment") return ESPPEligibilityExerciseTaxTreatment.Payment;
            if (code == "Payroll") return ESPPEligibilityExerciseTaxTreatment.Payroll;
            if (code == "1099") return ESPPEligibilityExerciseTaxTreatment.Form1099;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPPurchasePriceBasis enum");
        }

        [Transaction]
        public string TranslateEsppEligibilityExerciseTax(ESPPEligibilityExerciseTaxTreatment? code)
        {
            if (code == ESPPEligibilityExerciseTaxTreatment.Form1099) return "1099";
            if (code == ESPPEligibilityExerciseTaxTreatment.Payment) return "Payment";
            if (code == ESPPEligibilityExerciseTaxTreatment.Payroll) return "Payroll";
            throw new ArgumentException("Cannot translate ESPPEligibilityExerciseTaxTreatment enum to code.");
        }


        //espp_eligibility.relationshiptocompany
        [Transaction]
        public ESPPEligibilityRelationshiptoCompany TranslateEsppRelationshiptoCompany(string code)
        {
            if (code == "E") return ESPPEligibilityRelationshiptoCompany.E;
            if (code == "N") return ESPPEligibilityRelationshiptoCompany.N;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPEligibilityRelationshiptoCompany enum");
        }

        [Transaction]
        public string TranslateEsppRelationshiptoCompany(ESPPEligibilityRelationshiptoCompany? code)
        {
            if (code == ESPPEligibilityRelationshiptoCompany.E) return "E";
            if (code == ESPPEligibilityRelationshiptoCompany.N) return "N";
            throw new ArgumentException("Cannot translate ESPPEligibilityRelationshiptoCompany enum to code.");
        }


        //espp_eligibility.eligibilitystatus
        [Transaction]
        public ESPPEligibilityStatus TranslateEsppEligibilityStatus(int code)
        {
            if (code == 1) return ESPPEligibilityStatus.EligibleToEnroll;
            if (code == 2) return ESPPEligibilityStatus.NotEligibleToEnroll;
            if (code == 3) return ESPPEligibilityStatus.EligbleToEnrollAndMakeElections;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPEligibilityStatus enum");
        }

        [Transaction]
        public int TranslateEsppEligibilityStatus(ESPPEligibilityStatus code)
        {
            if (code == ESPPEligibilityStatus.EligibleToEnroll) return 1;
            if (code == ESPPEligibilityStatus.NotEligibleToEnroll) return 2;
            if (code == ESPPEligibilityStatus.EligbleToEnrollAndMakeElections) return 3;
            throw new ArgumentException("Cannot translate ESPPEligibilityStatus enum to code");
        }


        //espp_dispositions.dispositiontype
        [Transaction]
        public ESPPDispositionType TranslateEsppDispositionType(string code)
        {
            if (code == "S") return ESPPDispositionType.Sale;
            if (code == "C") return ESPPDispositionType.Certification;
            if (code == "B") return ESPPDispositionType.TransfertoOtherBroker;
            if (code == "G") return ESPPDispositionType.GiftNotToSpouse;
            if (code == "N") return ESPPDispositionType.TransfertoNonEsppAccount;
            if (code == "O") return ESPPDispositionType.OtherDisposition;
            if (code == "Q") return ESPPDispositionType.OtherQualifyingDisposition;
            if (code == "P") return ESPPDispositionType.TransfertoSpouse;
            if (code == "D") return ESPPDispositionType.QdroTransfer;
            if (code == "E") return ESPPDispositionType.TransfertoEstate;
            if (code == "T") return ESPPDispositionType.OtherTransfer;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPDispositionType enum");
        }

        [Transaction]
        public string TranslateEsppDispositionType(ESPPDispositionType code)
        {
            if (code == ESPPDispositionType.Sale)  return "S";
            if (code == ESPPDispositionType.Certification) return "C";
            if (code == ESPPDispositionType.TransfertoOtherBroker) return "B";
            if (code == ESPPDispositionType.GiftNotToSpouse) return "G";
            if (code == ESPPDispositionType.TransfertoNonEsppAccount) return "N";
            if (code == ESPPDispositionType.OtherDisposition) return "O";
            if (code == ESPPDispositionType.OtherQualifyingDisposition) return "Q";
            if (code == ESPPDispositionType.TransfertoSpouse) return "P";
            if (code == ESPPDispositionType.QdroTransfer) return "D";
            if (code == ESPPDispositionType.TransfertoEstate) return "E";
            if (code == ESPPDispositionType.OtherTransfer) return "T";
            throw new ArgumentException("Cannot translate ESPPDispositionType enum to code");
        }


        //espp_plan.grantdatedef
        [Transaction]
        public ESPPPlanGrantDateDefinition TranslatePlanGrantDateDefinition(string code)
        {
            if (code == "1") return ESPPPlanGrantDateDefinition.BeginningofOfferingPeriod;
            if (code == "2") return ESPPPlanGrantDateDefinition.BeginningofPurchasePeriod;
            if (code == "3") return ESPPPlanGrantDateDefinition.EnrollmentDate;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPPlanGrantDateDefinition enum");
        }
        
        [Transaction]
        public string TranslatePlanGrantDateDefinition(ESPPPlanGrantDateDefinition? code)
        {
            if (code == ESPPPlanGrantDateDefinition.BeginningofOfferingPeriod) return "1";
            if (code == ESPPPlanGrantDateDefinition.BeginningofPurchasePeriod) return "2";
            if (code == ESPPPlanGrantDateDefinition.EnrollmentDate) return "3";
            throw new ArgumentException("Cannot translate ESPPPlanGrantDateDefinition enum to code.");
        }


        //espp_offering_period.mid_cycle_decrease_allowed, espp_offering_period.mid_cycle_dec_allowed_times
        [Transaction]
        public ESPPPlanMidCycleDecrease TranslatePlanMidCycleDecrease(string code, int decCnt)
        {
            if (code == "Y" && decCnt >=1) return ESPPPlanMidCycleDecrease.LimitDecreasesTo;
            if (code == "Y") return ESPPPlanMidCycleDecrease.UnlimitedDecreases;
            if (code == "N") return ESPPPlanMidCycleDecrease.NoDecreasesAllowed;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPPlanMidCycleDecrease enum");
        }
        
        [Transaction]
        public string TranslatePlanMidCycleDecrease(ESPPPlanMidCycleDecrease? code)
        {
            if (code == ESPPPlanMidCycleDecrease.LimitDecreasesTo) return "Y";
            if (code == ESPPPlanMidCycleDecrease.UnlimitedDecreases) return "Y";
            if (code == ESPPPlanMidCycleDecrease.NoDecreasesAllowed) return "N";
            throw new ArgumentException("Cannot translate ESPPPlanMidCycleDecrease enum to code.");
        }


        //espp_offering_period.mid_cycle_increase_allowed, espp_offering_period.mid_cycle_inc_allowed_times
        [Transaction]
        public ESPPPlanMidCycleIncrease TranslatePlanMidCycleIncrease(string code, int incCnt)
        {
            if (code == "Y" && incCnt >=1) return ESPPPlanMidCycleIncrease.LimitIncreasesTo;
            if (code == "Y" ) return ESPPPlanMidCycleIncrease.UnlimitedIncreases;
            if (code == "N" ) return ESPPPlanMidCycleIncrease.NoIncreasesAllowed;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPPlanMidCycleIncrease enum");
        }

        [Transaction]
        public string TranslatePlanMidCycleIncrease(ESPPPlanMidCycleIncrease? code)
        {
            if (code == ESPPPlanMidCycleIncrease.LimitIncreasesTo) return "Y";
            if (code == ESPPPlanMidCycleIncrease.UnlimitedIncreases) return "Y";
            if (code == ESPPPlanMidCycleIncrease.NoIncreasesAllowed) return "N";
            throw new ArgumentException("Cannot translate ESPPPlanMidCycleDecrease enum to code.");
        }

        [Transaction]
        public ESPPMidCycleChange TranslatePlanMidCycleChange(string code, int incCnt)
        {
            if (code == "Y" && incCnt >= 1) return ESPPMidCycleChange.LimitChangesTo;
            if (code == "Y") return ESPPMidCycleChange.UnlimitedChanges;
            if (code == "N") return ESPPMidCycleChange.NoChangesAllowed;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPMidCycleChange enum");
        }

        [Transaction]
        public string TranslatePlanMidCycleChange(ESPPMidCycleChange? code)
        {
            if (code == ESPPMidCycleChange.LimitChangesTo) return "Y";
            if (code == ESPPMidCycleChange.UnlimitedChanges) return "Y";
            if (code == ESPPMidCycleChange.NoChangesAllowed) return "N";
            throw new ArgumentException("Cannot translate ESPPMidCycleChange enum to code.");
        }


        //espp_plan.cease_participate_sel_group
        [Transaction]
        public ESPPPlanParticpantWdSuspendRefund TranslatePlanParticpantWdSuspendRefund(string code)
        {
            if (code == "1") return ESPPPlanParticpantWdSuspendRefund.Withdraw;
            if (code == "2") return ESPPPlanParticpantWdSuspendRefund.withdrawsuspend;
            if (code == "3") return ESPPPlanParticpantWdSuspendRefund.Suspend;
            if (code == "4") return ESPPPlanParticpantWdSuspendRefund.withdrawBeforeXDays;
            if (code == "5") return ESPPPlanParticpantWdSuspendRefund.withdrawMandatoryPurchase;
            throw new ArgumentException("Cannot translate " + code + " to a ESPPPlanParticpantWdSuspendRefund enum");
        }

        [Transaction]
        public string TranslatePlanParticpantWdSuspendRefund(ESPPPlanParticpantWdSuspendRefund? code)
        {
            if (code == ESPPPlanParticpantWdSuspendRefund.Withdraw) return "1";
            if (code == ESPPPlanParticpantWdSuspendRefund.withdrawsuspend) return "2";
            if (code == ESPPPlanParticpantWdSuspendRefund.Suspend) return "3";
            if (code == ESPPPlanParticpantWdSuspendRefund.withdrawBeforeXDays) return "4";
            if (code == ESPPPlanParticpantWdSuspendRefund.withdrawMandatoryPurchase) return "5";
            throw new ArgumentException("Cannot translate ESPPPlanParticpantWdSuspendRefund enum to code.");
        }


        //espp_employee_transaction.contributiontype
        [Transaction]
        public ESPPContributionType TranslateESPPContributionType(string code)
        {
            if(code == "L") return ESPPContributionType.LumpSum;
            if(code == "P") return ESPPContributionType.Payroll;
            throw new ArgumentException("Cannot translate code to ESPPContributionType enum.");
        }

        [Transaction]
        public string TranslateESPPContributionType(ESPPContributionType code)
        {
            if (code == ESPPContributionType.LumpSum) return "L";
            if (code == ESPPContributionType.Payroll) return "P";
            throw new ArgumentException("Cannot translate ESPPContributionType enum to code.");
        }


        //espp_employee_transaction.transactiontypecode
        [Transaction]
        public string TranslatESPPEmployeeTransactionType(ESPPEmployeeTransactionType code)
        {
            if (code == ESPPEmployeeTransactionType.EmployeeContribution) return "EECONTRIB";
            if (code == ESPPEmployeeTransactionType.EmployerContribution) return "ERCONTRIB";
            if (code == ESPPEmployeeTransactionType.Purchase) return "PURCHASE";
            if (code == ESPPEmployeeTransactionType.Refund) return "TOREFUND";
            if (code == ESPPEmployeeTransactionType.LimitRefund) return "TOREFUNDL";
            if (code == ESPPEmployeeTransactionType.FractionalRefund) return "TOREFUNDF";
            if (code == ESPPEmployeeTransactionType.BalanceDebit) return "BALDEBIT";
            if (code == ESPPEmployeeTransactionType.CarryForward) return "BALCREDIT";
            if (code == ESPPEmployeeTransactionType.InitialBalanceForward) return "CARDFWD";
            if (code == ESPPEmployeeTransactionType.ShareFractionResidual) return "FRCTNRESID";
            if (code == ESPPEmployeeTransactionType.ShareLimitResidual) return "LIMITRESID";
            throw new ArgumentException("Cannot translate ESPPContributionType enum to code.");
        }
        
        [Transaction]
        public ESPPEmployeeTransactionType TranslatESPPEmployeeTransactionType(string code)
        {
            if (code == "EECONTRIB") return ESPPEmployeeTransactionType.EmployeeContribution;
            if (code == "ERCONTRIB") return ESPPEmployeeTransactionType.EmployerContribution;
            if (code == "PURCHASE") return ESPPEmployeeTransactionType.Purchase;
            if (code == "TOREFUND") return ESPPEmployeeTransactionType.Refund;
            if (code == "TOREFUNDL") return ESPPEmployeeTransactionType.LimitRefund;
            if (code == "TOREFUNDF") return ESPPEmployeeTransactionType.FractionalRefund;
            if (code == "BALDEBIT") return ESPPEmployeeTransactionType.BalanceDebit;
            if (code == "BALCREDIT") return ESPPEmployeeTransactionType.CarryForward;
            if (code == "CARDFWD") return ESPPEmployeeTransactionType.InitialBalanceForward;
            if (code == "FRCTNRESID") return ESPPEmployeeTransactionType.ShareFractionResidual;
            if (code == "LIMITRESID") return ESPPEmployeeTransactionType.ShareLimitResidual;
            throw new ArgumentException("Cannot translate code to ESPPEmployeeTransactionType enum.");
        }


        //espp_equityholder_payroll_data.payperiodfrequency
        [Transaction]
        public string TranslatePayPeriodFrequency(ESPPEquityholderPayPeriod code)
        {
            if (code == ESPPEquityholderPayPeriod.BiWeekly) return "BW";
            if (code == ESPPEquityholderPayPeriod.Monthly) return "MO";
            if (code == ESPPEquityholderPayPeriod.SemiMonthly) return "SM";
            if (code == ESPPEquityholderPayPeriod.Weekly) return "WK";
            throw new ArgumentException("Cannot translate PayPeriodFrequency enum to code.");
        }
        
        [Transaction]
        public ESPPEquityholderPayPeriod TranslatePayPeriodFrequency(string code)
        {
            if (code == "BW") return ESPPEquityholderPayPeriod.BiWeekly;
            if (code == "MO") return ESPPEquityholderPayPeriod.Monthly;
            if (code == "SM") return ESPPEquityholderPayPeriod.SemiMonthly;
            if (code == "WK") return ESPPEquityholderPayPeriod.Weekly;
            throw new ArgumentException("Cannot translate  code to PayPeriodFrequency enum.");
        }


        //ems_connector_file.name
        [Transaction]
        public string TranslateESPPFilterType(ESPPFilterType code)
        {
            if (code == ESPPFilterType.Standard) return "S";
            if (code == ESPPFilterType.TypeOne) return "I";
            if (code == ESPPFilterType.TypeTwo) return "II";
            throw new ArgumentException("Cannot translate ESPPFilterType enum to code.");
        }
       
        [Transaction]
        public ESPPFilterType TranslateESPPFilterType(string code)
        {
            if (code == "S") return ESPPFilterType.Standard;
            if (code == "I") return ESPPFilterType.TypeOne;
            if (code == "II") return ESPPFilterType.TypeTwo;
            throw new ArgumentException("Cannot translate code to ESPPFilterType enum.");
        }


        //espp_plan.applymidcyclechangeto
        [Transaction]
        public string TranslateESPPApplyMidCycleChangeTo(ESPPApplyMidCycleChangeTo code)
        {
            if (code == ESPPApplyMidCycleChangeTo.OfferingPeriod) return "O";
            if (code == ESPPApplyMidCycleChangeTo.PurchasePeriod) return "P";
            throw new ArgumentException("Cannot translate ESPPApplyMidCycleChangeTo enum to code.");
        }
        [Transaction]
        public ESPPApplyMidCycleChangeTo TranslateESPPApplyMidCycleChangeTo(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                code = code.Trim().ToUpper();
                if (code == "O") return ESPPApplyMidCycleChangeTo.OfferingPeriod;
                if (code == "P") return ESPPApplyMidCycleChangeTo.PurchasePeriod;
            }
            throw new ArgumentException("Cannot translate code to ESPPApplyMidCycleChangeTo enum.");
        }


        //espp_plan.calendarfiscalyear
        [Transaction]
        public string TranslateESPPCalendarFiscalYear(ESPPCalendarFiscalYear code)
        {
            if (code == ESPPCalendarFiscalYear.CalendarYear) return "C";
            if (code == ESPPCalendarFiscalYear.FiscalPeriod) return "F";
            throw new ArgumentException("Cannot translate ESPPCalendarFiscalYear enum to code.");
        }

        [Transaction]
        public ESPPCalendarFiscalYear TranslateESPPCalendarFiscalYear(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                code = code.Trim().ToUpper();
                if (code == "C") return ESPPCalendarFiscalYear.CalendarYear;
                if (code == "F") return ESPPCalendarFiscalYear.FiscalPeriod;
            }
            throw new ArgumentException("Cannot translate code to ESPPCalendarFiscalYear enum.");
        }


        //espp_plan.rollforwardon
        [Transaction]
        public string TranslateESPPRollForwardOn(ESPPRollForwardOn code)
        {
            if (code == ESPPRollForwardOn.EnrollmentPeriod) return "E";
            if (code == ESPPRollForwardOn.Purchase) return "P";
            throw new ArgumentException("Cannot translate ESPPRollForwardOn enum to code.");
        }

        [Transaction]
        public ESPPRollForwardOn TranslateESPPRollForwardOn(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                code = code.Trim().ToUpper();
                if (code == "E") return ESPPRollForwardOn.EnrollmentPeriod;
                if (code == "P") return ESPPRollForwardOn.Purchase;
            }
            throw new ArgumentException("Cannot translate code to ESPPRollForwardOn enum.");
        }


        //espp_plan.offeringunits
        [Transaction]
        public string TranslateESPPOfferingUnits(ESPPOfferingUnits code)
        {
            if (code == ESPPOfferingUnits.Day) return "D";
            if (code == ESPPOfferingUnits.Month) return "M";
            throw new ArgumentException("Cannot translate ESPPOfferingUnits enum to code.");
        }

        [Transaction]
        public ESPPOfferingUnits TranslateESPPOfferingUnits(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                code = code.Trim().ToUpper();
                if (code == "D") return ESPPOfferingUnits.Day;
                if (code == "M") return ESPPOfferingUnits.Month;
            }
            throw new ArgumentException("Cannot translate code to ESPPOfferingUnits enum.");
        }


        //espp_payroll_election.electiontype & espp_payroll_election_history.electiontype
        [Transaction]
        public string TranslateESPPPayrollElectionType(ESPPPayrollElectionType code)
        {
            if (code == ESPPPayrollElectionType.EnrollmentPeriodChange) return "E";
            if (code == ESPPPayrollElectionType.MidcycleChange) return "M";
            throw new ArgumentException("Cannot translate ESPPPayrollElectionType enum to code.");
        }
        
        [Transaction]
        public ESPPPayrollElectionType TranslateESPPPayrollElectionType(string code)
        {
            if (!string.IsNullOrWhiteSpace(code))
            {
                code = code.Trim().ToUpper();
                if (code == "E") return ESPPPayrollElectionType.EnrollmentPeriodChange;
                if (code == "M") return ESPPPayrollElectionType.MidcycleChange;
            }
            throw new ArgumentException("Cannot translate code to ESPPPayrollElectionType enum.");
        }
    }
}


