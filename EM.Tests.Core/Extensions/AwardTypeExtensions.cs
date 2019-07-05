using System;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Tests.Core.Extensions
{
    public static class AwardTypeExtensions
    {
        public static AwardType StripPerformanceAwardType(this AwardType awardType)
        {
            switch (awardType)
            {
                case AwardType.CPSUB:
                case AwardType.CPSUM:
                    return AwardType.CPSU;
                case AwardType.PSSB:
                case AwardType.PSSM:
                    return AwardType.PSS;
                case AwardType.PSUB:
                case AwardType.PSUM:
                    return AwardType.PSU;
                default:
                    return awardType;
            }
        }

        public static AwardType WithPerformanceAwardType(this AwardType awardType, PerformanceAwardType performanceAwardType)
        {
            awardType = StripPerformanceAwardType(awardType);
            if (performanceAwardType == PerformanceAwardType.None)
            {
                return awardType;
            }
            else if (performanceAwardType == PerformanceAwardType.Banking)
            {
                switch (awardType)
                {
                    case AwardType.CPSU:
                        return AwardType.CPSUB;
                    case AwardType.PSS:
                        return AwardType.PSSB;
                    case AwardType.PSU:
                        return AwardType.PSUB;
                    default:
                        throw new ArgumentException("Invalid award type: " + awardType.GetDescription());
                }
            }
            else if (performanceAwardType == PerformanceAwardType.Multiplier)
            {
                switch (awardType)
                {
                    case AwardType.CPSU:
                        return AwardType.CPSUM;
                    case AwardType.PSS:
                        return AwardType.PSSM;
                    case AwardType.PSU:
                        return AwardType.PSUM;
                    default:
                        throw new ArgumentException("Invalid award type: " + awardType.GetDescription());
                }
            }
            else
            {
                throw new ArgumentException("Invalid performance award type: " + performanceAwardType.GetDescription());
            }
        }

        public static PerformanceAwardType GetPerformanceAwardType(this AwardType awardType)
        {
            switch (awardType)
            {
                case AwardType.CPSUB:
                case AwardType.PSSB:
                case AwardType.PSUB:
                case AwardType.PNQ:
                    return PerformanceAwardType.Banking;
                case AwardType.CPSUM:
                case AwardType.PSSM:
                case AwardType.PSUM:
                    return PerformanceAwardType.Multiplier;
                default:
                    throw new ArgumentException("Not a performance award type: " + awardType.GetDescription());
            }
        }

        public static bool IsCashSettled(this AwardType awardType)
        {
            switch (awardType)
            {
                case AwardType.CSAR:
                case AwardType.CPSU:
                case AwardType.CRSU:
                case AwardType.CPSUM:
                case AwardType.CPSUB:
                    return true;
                default:
                    return false;
            }
        }
    }
}
