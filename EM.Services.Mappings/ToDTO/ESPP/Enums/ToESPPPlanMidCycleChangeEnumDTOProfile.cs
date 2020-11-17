using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ToESPPPlanMidCycleChangeEnumDTOProfile to string
    /// </summary>
    public class ToESPPPlanMidCycleChangeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPMidCycleChange, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}