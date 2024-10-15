using AutoMapper;
using EM.BusinessLogic.Connectors.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors.Enums
{
    /// <summary>
    /// ConnectorType to string
    /// </summary>
    public class ToConnectorTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}