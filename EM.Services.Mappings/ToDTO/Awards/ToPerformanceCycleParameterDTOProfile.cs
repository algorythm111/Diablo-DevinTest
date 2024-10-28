using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// performanceCycleParameter to performanceCycleParameterPTO
    /// </summary>
    public class ToPerformanceCycleParameterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceCycleParameter, PerformanceCycleParameterDTO>().IgnoreAllNonExisting();
        }
    }
}