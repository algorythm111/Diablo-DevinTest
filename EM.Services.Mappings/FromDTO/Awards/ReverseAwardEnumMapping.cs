using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// string to enums for automapper
    /// </summary>
    public static class ReverseAwardEnumMapping
    {
        /// <summary>
        /// Maps from AwardType
        /// </summary>
        /// <param name="awardType"></param>
        /// <returns></returns>
        public static AwardType MapAwardType(string awardType)
        {
            return awardType.GetValueFromDescription<AwardType>();
        }

        /// <summary>
        /// Maps from AwardType also handles nullable awards
        /// </summary>
        /// <param name="awardType"></param>
        /// <returns></returns>
        public static AwardType? MapNullableAwardType(string awardType)
        {
            if (string.IsNullOrEmpty(awardType))
            {
                return null;
            }
            return awardType.ToUpper().GetValueFromDescription<AwardType>();
        }

        /// <summary>
        /// Maps from List&lt;AwardPaymentMethod&gt;
        /// </summary>
        /// <param name="awardPaymentMethods"></param>
        /// <returns></returns>
        public static List<AwardPaymentMethod> MapAwardPaymentMethodCollection(List<string> awardPaymentMethods)
        {
            return awardPaymentMethods.Select(item => item.GetValueFromDescription<AwardPaymentMethod>()).ToList();
        }

        /// <summary>
        /// Maps from List&lt;ShareElectionMethod&gt;
        /// </summary>
        /// <param name="shareElectionMethods"></param>
        /// <returns></returns>
        public static List<ShareElectionMethod> MapShareElectionMethodCollection(List<string> shareElectionMethods)
        {
            return shareElectionMethods.Select(item => item.GetValueFromDescription<ShareElectionMethod>()).ToList();
        }

        /// <summary>
        /// Maps from DividendEquivalentType
        /// </summary>
        /// <param name="dividendEquivalentType"></param>
        /// <returns></returns>
        public static DividendEquivalentType MapDividendEquivalentType(string dividendEquivalentType)
        {
            if (dividendEquivalentType == "") return DividendEquivalentType.NA;
            if (dividendEquivalentType == "Cash") return DividendEquivalentType.Cash;
            return dividendEquivalentType.GetValueFromDescription<DividendEquivalentType>();
        }

        /// <summary>
        /// Maps from DividendEquivalentVestingMethod
        /// </summary>
        /// <param name="dividendEquivalentVestingMethod"></param>
        /// <returns></returns>
        public static DividendEquivalentVestingMethod MapDividendEquivalentVestingMethod(string dividendEquivalentVestingMethod)
        {
            return dividendEquivalentVestingMethod.GetValueFromDescription<DividendEquivalentVestingMethod>();
        }

        /// <summary>
        /// Maps from AwardPaymentMethod
        /// </summary>
        /// <param name="awardPaymentMethod"></param>
        /// <returns></returns>
        public static AwardPaymentMethod MapAwardPaymentMethod(string awardPaymentMethod)
        {
            return awardPaymentMethod.GetValueFromDescription<AwardPaymentMethod>();
        }

        /// <summary>
        /// Maps from GrantStatus
        /// </summary>
        /// <param name="awardStatus"></param>
        /// <returns></returns>
        public static GrantStatus MapAwardStatus(string awardStatus)
        {
            return awardStatus.GetValueFromDescription<GrantStatus>();
        }

        /// <summary>
        /// Maps from AwardSuspensionType
        /// </summary>
        /// <param name="awardSuspensionType"></param>
        /// <returns></returns>
        public static AwardSuspensionType MapAwardSuspensionType(string awardSuspensionType)
        {
            return awardSuspensionType.GetValueFromDescription<AwardSuspensionType>();
        }

        /// <summary>
        /// Maps from EmployeeAwardAccountingMethod
        /// </summary>
        /// <param name="employeeAwardAccountingMethod"></param>
        /// <returns></returns>
        public static EmployeeAwardAccountingMethod MapEmployeeAwardAccountingMethod(string employeeAwardAccountingMethod)
        {
            return employeeAwardAccountingMethod.GetValueFromDescription<EmployeeAwardAccountingMethod>();
        }

        /// <summary>
        /// Maps from GrantActionStatus
        /// </summary>
        /// <param name="grantActionStatus"></param>
        /// <returns></returns>
        public static GrantActionStatus MapGrantActionStatus(string grantActionStatus)
        {
            return grantActionStatus.GetValueFromDescription<GrantActionStatus>();
        }

        /// <summary>
        /// Maps from GrantStatus
        /// </summary>
        /// <param name="grantStatus"></param>
        /// <returns></returns>
        public static GrantStatus MapGrantStatus(string grantStatus)
        {
            return grantStatus.GetValueFromDescription<GrantStatus>();
        }

        /// <summary>
        /// Maps from PerformanceAwardType
        /// </summary>
        /// <param name="performanceAwardType"></param>
        /// <returns></returns>
        public static PerformanceAwardType MapPerformanceAwardType(string performanceAwardType)
        {
            return performanceAwardType.GetValueFromDescription<PerformanceAwardType>();
        }

        /// <summary>
        /// Maps from PerformanceType
        /// </summary>
        /// <param name="performanceType"></param>
        /// <returns></returns>
        public static PerformanceTreatmentType MapPerformanceType(string performanceType)
        {
            return performanceType.GetValueFromDescription<PerformanceTreatmentType>();
        }

        /// <summary>
        /// Maps from ShareElectionMethod
        /// </summary>
        /// <param name="shareElectionMethod"></param>
        /// <returns></returns>
        public static ShareElectionMethod MapShareElectionMethod(string shareElectionMethod)
        {
            return shareElectionMethod.GetValueFromDescription<ShareElectionMethod>();
        }

        /// <summary>
        /// Maps from ElectionMethod
        /// </summary>
        /// <param name="electionMethod"></param>
        /// <returns></returns>
        public static ElectionMethod MapElectionMethod(string electionMethod)
        {
            return electionMethod.GetValueFromDescription<ElectionMethod>();
        }

        /// <summary>
        /// Maps from SpecialInstructions
        /// </summary>
        /// <param name="specialInstructions"></param>
        /// <returns></returns>
        public static SpecialInstructions MapSpecialInstructions(string specialInstructions)
        {
            return specialInstructions.GetValueFromDescription<SpecialInstructions>();
        }

        /// <summary>
        /// Mpas from CancellationReason
        /// </summary>
        /// <param name="cancellationReason"></param>
        /// <returns></returns>
        public static CancellationReason? MapCancellationReason(string cancellationReason)
        {
            if (!string.IsNullOrEmpty(cancellationReason))
            {
                return cancellationReason.GetValueFromDescription<CancellationReason>();
            }
            return null;
        }

        /// <summary>
        /// Map Vest Frequency string to Vest Frequency enum
        /// </summary>
        /// <param name="vestFrequency"></param>
        /// <returns></returns>
        public static VestFrequency? MapVestFrequency(string vestFrequency)
        {
            if (!string.IsNullOrEmpty(vestFrequency))
            {
                return vestFrequency.GetValueFromDescription<VestFrequency>();
            }
            return null;
        }

        /// <summary>
        /// Map Vest Grant type string to Vest Grant Type enum
        /// </summary>
        /// <param name="vestGrantType"></param>
        /// <returns></returns>
        public static VestGrantType? MapVestGrantType(string vestGrantType)
        {
            if (!string.IsNullOrEmpty(vestGrantType))
            {
                return vestGrantType.GetValueFromDescription<VestGrantType>();
            }
            return null;
        }

        /// <summary>
        /// Map Profit Interest Vesting type string to Vesting Type enum
        /// </summary>
        /// <param name="vestingType"></param>
        /// <returns></returns>
        public static ProfitInterestVestingType? MapProfitInterestVestingType(string vestingType)
        {
            if (!string.IsNullOrEmpty(vestingType))
            {
                return vestingType.GetValueFromDescription<ProfitInterestVestingType>();
            }
            return null;
        }

        /// <summary>
        /// Map Profit Interest Distribution type string to Vesting Type enum
        /// </summary>
        /// <param name="ProfitInterestDistributionMethod"></param>
        /// <returns></returns>
        public static ProfitInterestDistributionType? MapProfitInterestDistributionType(string profitInterestDistributionMethod)
        {
            if (!string.IsNullOrEmpty(profitInterestDistributionMethod))
            {
                return profitInterestDistributionMethod.GetValueFromDescription<ProfitInterestDistributionType>();
            }
            return null;
        }
    }
}