using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// ReleaseTermType to string
    /// </summary>
    public class ToReleaseTermTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReleaseTermType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}