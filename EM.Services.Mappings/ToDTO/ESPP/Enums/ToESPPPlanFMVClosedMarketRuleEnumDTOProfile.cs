using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ESPPPlanFMVClosedMarketRule to string
    /// </summary>
    public class ToESPPPlanFMVClosedMarketRuleEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanFMVClosedMarketRule, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}