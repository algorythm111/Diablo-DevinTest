using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// AwardTerminationConfiguration to AwardTerminationConfigurationDTO
    /// </summary>
    public class ToAwardTerminationConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTerminationConfiguration, AwardTerminationConfigurationDTO>();
        }
    }
}