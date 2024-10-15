using EM.BusinessLogic.Common.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Common
{
    /// <summary>
    /// string to enums for automapper
    /// </summary>
    public static class ReverseCommonEnumMapping
    {
        /// <summary>
        /// Map Periodic Unit Type string to Common Date type enum
        /// </summary>
        /// <param name="periodicUnitType"></param>
        /// <returns></returns>
        [Trace]
        public static CommonDateType? MapPeriodicUnitType(string periodicUnitType)
        {
            if (!string.IsNullOrEmpty(periodicUnitType))
            {
                return periodicUnitType.GetValueFromDescription<CommonDateType>();
            }
            return null;
        }
    }
}