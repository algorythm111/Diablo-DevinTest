using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// ScheduleFrequency to string
    /// </summary>
    public class ToScheduleFrequencyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ScheduleFrequency, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}