using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// DividendEquivalentVestingMethod to string
    /// </summary>
    public class ToDividendEquivalentVestingMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DividendEquivalentVestingMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}