using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPlanShallow to ESPPPlanShallowDTO
    /// </summary>
    public class ToESPPPlanShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanShallow, ESPPPlanShallowDTO>()
                .IgnoreAllNonExisting();
        }
    }
}