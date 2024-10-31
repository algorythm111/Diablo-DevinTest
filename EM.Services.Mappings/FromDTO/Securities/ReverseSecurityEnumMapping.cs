using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// strings to enum for automapper
    /// </summary>
    public static class ReverseSecurityEnumMapping
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="securityType"></param>
        /// <returns></returns>
        [Trace]
        public static SecurityType? MapSecurityType(string securityType)
        {
            if (!string.IsNullOrEmpty(securityType))
            {
                return securityType.GetValueFromDescription<SecurityType>();
            }
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="generalBasis"></param>
        /// <returns></returns>
        [Trace]
        public static GeneralBasis MapGeneralBasis(string generalBasis)
        {
            return generalBasis.GetValueFromDescription<GeneralBasis>();
        }

        [Trace]
        public static ParticipationCapBasis? MapParticipationCapBasis(string participationCapBasisCode)
        {
            if (string.IsNullOrEmpty(participationCapBasisCode))
            {
                return null;
            }

            return participationCapBasisCode.GetValueFromDescription<ParticipationCapBasis>();
        }

        [Trace]
        public static DividendPayout? MapDividendPayout(string dividendPayoutCode)
        {
            if (string.IsNullOrEmpty(dividendPayoutCode))
            {
                return null;
            }

            return dividendPayoutCode.GetValueFromDescription<DividendPayout>();
        }

        [Trace]
        public static AccrualDaysType? MapAccrualDaysType(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            return code.GetValueFromDescription<AccrualDaysType>();
        }

        [Trace]
        public static DividendsPaidIn? MapDividendsPaidIn(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            return code.GetValueFromDescription<DividendsPaidIn>();
        }

        [Trace]
        public static DividendPaymentPriceCalculation? MapDividendPaymentPriceCalculation(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            return code.GetValueFromDescription<DividendPaymentPriceCalculation>();
        }

        [Trace]
        public static LiquidationRightsPreference? MapLiquidationRightsPreference(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            return code.GetValueFromDescription<LiquidationRightsPreference>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="issueStatus"></param>
        /// <returns></returns>
        [Trace]
        public static IssueStatus MapIssueStatus(string issueStatus)
        {
            return issueStatus.GetValueFromDescription<IssueStatus>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="issueType"></param>
        /// <returns></returns>
        [Trace]
        public static IssueType MapIssueType(string issueType)
        {
            return issueType.GetValueFromDescription<IssueType>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="issueType"></param>
        /// <returns></returns>
        [Trace]
        public static IssueType? MapNullableIssueType(string issueType)
        {
            if (string.IsNullOrEmpty(issueType))
            {
                return null;
            }
            return issueType.GetValueFromDescription<IssueType>();
        }

        /// <summary>
        /// Translate string to enum using description
        /// </summary>
        /// <param name="splitType"></param>
        /// <returns></returns>
        [Trace]
        public static SplitType? MapSplitType(string splitType)
        {
            if (string.IsNullOrEmpty(splitType))
            {
                return null;
            }
            return splitType.GetValueFromDescription<SplitType>();
        }

        /// <summary>
        /// Translate string to enum using description
        /// </summary>
        /// <param name="seedCapitalSecurityIssueStatus"></param>
        /// <returns></returns>
        [Trace]
        public static SeedCapitalSecurityIssueStatus? MapSeedCapitalSecurityIssueStatus(
            string seedCapitalSecurityIssueStatus)
        {
            if (string.IsNullOrEmpty(seedCapitalSecurityIssueStatus))
            {
                return null;
            }
            return seedCapitalSecurityIssueStatus.GetValueFromDescription<SeedCapitalSecurityIssueStatus>();
        }
    }
}