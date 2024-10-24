using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ConnectorCompanyFile to ConnectorCompanyFileDTO
    /// </summary>
    public class ToConnectorCompanyFileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorCompanyFile, ConnectorCompanyFileDTO>().IgnoreAllNonExisting();
        }
    }
}