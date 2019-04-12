using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<FilterConfigurationDTO, FilterConfigurationDefinition>().IgnoreAllNonExisting();
        }
    }
}