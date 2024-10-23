using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{/// <summary>
/// ESPPPlanMidCycleDecrease to string
/// </summary>
    public class ToESPPPlanMidCycleDecreaseEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanMidCycleDecrease, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}