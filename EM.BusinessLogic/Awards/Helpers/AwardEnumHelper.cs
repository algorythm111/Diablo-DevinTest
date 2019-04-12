using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards.Helpers
{
    public static class AwardEnumHelper
    {
        public static bool IsPerformance(this AwardType awardType)
        {
            var perfTypes = new List<AwardType>
            {
                AwardType.CPSU,
                AwardType.CPSUB,
                AwardType.CPSUM,
                AwardType.PNQ,
                AwardType.PSA,
                AwardType.PSS,
                AwardType.PSSB,
                AwardType.PSSM,
                AwardType.PSU,
                AwardType.PSUB,
                AwardType.PSUM,
            };

            if (perfTypes.Contains(awardType)) return true;
            return false;
        }

        public static bool SupportsDEU(this AwardType awardType)
        {
            var deuTypes = new List<AwardType>
            {
                AwardType.CPSU,
                AwardType.CPSUM,
                AwardType.CPSUB,
                AwardType.CRSU,
                AwardType.RSU,
                AwardType.PSU,
                AwardType.PSUB,
                AwardType.PSUM,
            };

            if (deuTypes.Contains(awardType)) return true;
            return false;
        }

        public static bool IsBankingModel(this AwardType awardType)
        {
            var models = new List<AwardType>
            {
                AwardType.CPSUB,
                AwardType.PSSB,
                AwardType.PSUB,
                AwardType.PNQ
            };
            if (models.Contains(awardType)) return true;
            return false;
        }

        public static bool IsMultiplierModel(this AwardType awardType)
        {
            var models = new List<AwardType>
            {
                AwardType.CPSUM,
                AwardType.PSSM,
                AwardType.PSUM
            };
            if (models.Contains(awardType)) return true;
            return false;
        }

        public static bool IsOptionGrant(this AwardType awardType)
        {
            var models = new List<AwardType>
            {
                AwardType.CSAR,
                AwardType.SSAR,
                AwardType.NQSO,
                AwardType.ISO,
                AwardType.PNQ
            };
            if (models.Contains(awardType)) return true;
            return false;
        }

        public static bool IsUnitType(this AwardType awardType)
        {
            var models = new List<AwardType>
            {
                AwardType.RSU,
                AwardType.CRSU,
                AwardType.PSU,
                AwardType.PSUB,
                AwardType.PSUM
            };
            if (models.Contains(awardType)) return true;
            return false;
        }
    }
}
