using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// GrantStatus to string
    /// </summary>
    public class ToGrantStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}