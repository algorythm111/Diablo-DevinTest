using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// AwardSuspensionType to string
    /// </summary>
    public class ToAwardSuspensionTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardSuspensionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}