using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// BlackoutPeriodDTO to BlackoutPeriod
    /// </summary>
    public class ToBlackoutPeriodDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BlackoutPeriod, BlackoutPeriodDTO>()
                .IgnoreAllNonExisting();
        }
    }
}