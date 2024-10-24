using AutoMapper;
using EM.BusinessLogic.Analytics.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics.Enums
{
    /// <summary>
    /// <see cref="CarveOutBasis"/> to <see cref="string"/>
    /// </summary>
    public class ToCarveOutBasisDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CarveOutBasis, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}