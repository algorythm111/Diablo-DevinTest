using System;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// string to enums
    /// </summary>
    public static class ReverseESPPEnumMapping
    {
        /// <summary>
        /// Maps ESPPEnrollmentStatus
        /// </summary>
        /// <param name="esppEnrollmentStatus"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPEnrollmentStatus MapESPPEnrollmentStatus(string esppEnrollmentStatus)
        {
            return esppEnrollmentStatus.GetValueFromDescription<ESPPEnrollmentStatus>();
        }

        /// <summary>
        /// Maps ESPPPlanAccounting
        /// </summary>
        /// <param name="esppPlanAccounting"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanAccounting MapEsppPlanAccounting(string esppPlanAccounting)
        {
            return esppPlanAccounting.GetValueFromDescription<ESPPPlanAccounting>();
        }

        /// <summary>
        /// Maps ESPPPlanBlackScholesCalcType
        /// </summary>
        /// <param name="bsCalcType"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanBlackScholesCalcType MapEsppBlackScholesCalcType(string bsCalcType)
        {
            return bsCalcType.GetValueFromDescription<ESPPPlanBlackScholesCalcType>();
        }

        /// <summary>
        /// Maps ESPPPlanFMVClosedMarketRule
        /// </summary>
        /// <param name="fmvClosedMarketRule"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanFMVClosedMarketRule MapEsppPlanFmvClosedMarketRule(string fmvClosedMarketRule)
        {
            return fmvClosedMarketRule.GetValueFromDescription<ESPPPlanFMVClosedMarketRule>();
        }

        /// <summary>
        /// Maps ESPPPlanFMVDayRule
        /// </summary>
        /// <param name="fmvDayRule"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanFMVDayRule MapEsppPlanFmvDayRule(string fmvDayRule)
        {
            return fmvDayRule.GetValueFromDescription<ESPPPlanFMVDayRule>();
        }

        /// <summary>
        /// Maps MapEsppPayPeriodFrequency
        /// </summary>
        /// <param name="payPeriodFrequency"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPEquityholderPayPeriod MapEsppPayPeriodFrequency(string payPeriodFrequency)
        {
            return payPeriodFrequency.GetValueFromDescription<ESPPEquityholderPayPeriod>();
        }


        /// <summary>
        /// Maps ESPPPlanFMVDef
        /// </summary>
        /// <param name="fmvType"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanFMVDef MapESPPFMVType(string fmvType)
        {
            return fmvType.GetValueFromDescription<ESPPPlanFMVDef>();
        }


        /// <summary>
        /// Maps ESPPPlanGrantDateDefinition
        /// </summary>
        /// <param name="esppGrantDateDefinition"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanGrantDateDefinition MapEsppPlanGrantDateDefinition(string esppGrantDateDefinition)
        {
            return esppGrantDateDefinition.GetValueFromDescription<ESPPPlanGrantDateDefinition>();
        }
        /// <summary>
        /// Maps ESPPPlanMidCycleDecrease
        /// </summary>
        /// <param name="esppPlanMidcycleDecrease"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanMidCycleDecrease MapEsppPlanMidCycleDecrease(string esppPlanMidcycleDecrease)
        {
            return esppPlanMidcycleDecrease.GetValueFromDescription<ESPPPlanMidCycleDecrease>();
        }

        /// <summary>
        /// Maps ESPPPlanMidCycleIncrease
        /// </summary>
        /// <param name="esppPlanMidcycleIncrease"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanMidCycleIncrease MapEsppPlanMidCycleIncrease(string esppPlanMidcycleIncrease)
        {
            return esppPlanMidcycleIncrease.GetValueFromDescription<ESPPPlanMidCycleIncrease>();
        }

        /// <summary>
        /// Maps MapESPPMidCycleChange
        /// </summary>
        /// <param name="esppMidCycleChange"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPMidCycleChange MapESPPMidCycleChange(string esppMidCycleChange)
        {
            return esppMidCycleChange.GetValueFromDescription<ESPPMidCycleChange>();
        }


        /// <summary>
        /// Maps ESPPPlanPostPurchaseResidualHandling
        /// </summary>
        /// <param name="esppResidualHandling"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPlanPostPurchaseResidualHandling MapEsppPlanPostPurchaseResidualHandling(string esppResidualHandling)
        {
            return esppResidualHandling.GetValueFromDescription<ESPPPlanPostPurchaseResidualHandling>();
        }
        /// <summary>
        /// Maps ESPPPurchasePriceBasis
        /// </summary>
        /// <param name="esppPurchasePriceBasis"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPPurchasePriceBasis MapEsppPurchasePriceBasis(string esppPurchasePriceBasis)
        {
            return esppPurchasePriceBasis.GetValueFromDescription<ESPPPurchasePriceBasis>();
        }

        /// <summary>
        /// Maps TerminationContributionTreatment
        /// </summary>
        /// <param name="terminationContributionTreatment"></param>
        /// <returns></returns>
        [Transaction]
        public static TerminationContributionTreatment MapTerminationContributionTreatment(
            string terminationContributionTreatment)
        {
            return terminationContributionTreatment.GetValueFromDescription<TerminationContributionTreatment>();
        }

        /// <summary>
        /// Maps ESPPOfferingPeriodStatus
        /// </summary>
        /// <param name="esppOfferingPeriodStatus"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPOfferingPeriodStatus MapEsppOfferingPeriodStatus(string esppOfferingPeriodStatus)
        {
            return esppOfferingPeriodStatus.GetValueFromDescription<ESPPOfferingPeriodStatus>();
        }


        /// <summary>
        /// Maps ESPPDispositionType
        /// </summary>
        /// <param name="esppDispositionType"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPDispositionType MapEsppDispositionType(string esppDispositionType)
        {
            return esppDispositionType.GetValueFromDescription<ESPPDispositionType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="contributionType"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPContributionType MapESPPContributionType(string contributionType)
        {
            return contributionType.GetValueFromDescription<ESPPContributionType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="transactionType"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPEmployeeTransactionType MapESPPEmployeeTransactionType(string transactionType)
        {
            return transactionType.GetValueFromDescription<ESPPEmployeeTransactionType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eligibilityStatus"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPEligibilityStatus MapESPPEligibilityStatus(string eligibilityStatus)
        {
            return eligibilityStatus.GetValueFromDescription<ESPPEligibilityStatus>();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="eligibilityRelationship"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPEligibilityRelationshiptoCompany MapESPPEligibilityRelationshiptoCompany(string eligibilityRelationship)
        {
            return eligibilityRelationship.GetValueFromDescription<ESPPEligibilityRelationshiptoCompany>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="eligibilityExerciseTaxTreatment"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPEligibilityExerciseTaxTreatment MapESPPEligibilityExerciseTax(string eligibilityExerciseTaxTreatment)
        {
            return eligibilityExerciseTaxTreatment.GetValueFromDescription<ESPPEligibilityExerciseTaxTreatment>();
        }
        /// <summary>
        /// Used to convert Description to Enum Value. On ArgumentException try to resolve with Enum Name instead. 
        /// </summary>
        /// <param name="electionStatus"></param>
        /// <returns></returns>
        [Transaction]
        public static ESPPElectionStatus MapESPPElectionStatus(string electionStatus)
        {
            ESPPElectionStatus enumValue = ESPPElectionStatus.None;
            try
            {
                enumValue = electionStatus.GetValueFromDescription<ESPPElectionStatus>();
            }
            catch (ArgumentException ae)
            {
                if (!Enum.TryParse<ESPPElectionStatus>(electionStatus, out enumValue))
                {
                    throw ae;
                }
            }
            return enumValue;
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="transactionType"></param>
        ///// <returns></returns>
        //public static TransactionType MapTransactionType(string transactionType)
        //{
        //    return transactionType.GetValueFromDescription<TransactionType>();
        //}


    }
}