using EM.BusinessLogic.Home.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Home
{
    /// <summary>
    /// mappings for widget
    /// </summary>
    public static class ReverseWidgetMapping
    {
        /// <summary>
        /// Map for string to widgetenum
        /// </summary>
        /// <param name="widget"></param>
        /// <returns></returns>
        [Trace]
        public static WidgetEnum MapWidgetEnum(string widget)
        {
            return widget.GetValueFromDescription<WidgetEnum>();
        }
    }
}