using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// TransferJob to TransferJobDTO
    /// </summary>
    public class ToConnectorFileDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorFile, ConnectorFileDTO>().IgnoreAllNonExisting();
        }
    }
}
