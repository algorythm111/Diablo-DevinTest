using AutoMapper;
using EM.BusinessLogic.Awards.Overrides;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// ServicePeriodOverrideDTO to ServicePeriodOverride
    /// </summary>
    public class FromServicePeriodOverrideDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriodOverrideDTO, ServicePeriodOverride>();
        }
    }
}