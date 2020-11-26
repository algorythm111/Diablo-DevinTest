using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// AwardType to string
    /// </summary>
    public class ToAwardTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}