using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// FilterConfigurationDefinition to FilterConfigurationDTO
    /// </summary>
    public class ToFilterConfigurationDTO : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FilterConfigurationDefinition, FilterConfigurationDTO>().IgnoreAllNonExisting();
        }
    }
}