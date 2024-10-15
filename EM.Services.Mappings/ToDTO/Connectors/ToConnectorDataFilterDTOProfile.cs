using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ConnectorDataFilter to ConnectorDataFilterDTO
    /// </summary>
    public class ToConnectorDataFilterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorDataFilter, ConnectorDataFilterDTO>();
        }
    }
}