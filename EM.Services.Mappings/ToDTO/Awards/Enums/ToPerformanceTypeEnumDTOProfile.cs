using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// PerformanceType to string
    /// </summary>
    public class ToPerformanceTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceTreatmentType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}