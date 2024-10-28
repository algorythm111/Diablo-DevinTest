using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// FilterConfigurationDTO to FilterConfigurationDefinition
    /// </summary>
    public class FromFilterConfigurationDTO : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FilterConfigurationDTO, FilterConfigurationDefinition>().IgnoreAllNonExisting();
        }
    }
}