using AutoMapper;
using EM.BusinessLogic.Connectors.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Brokers.Enums
{
    /// <summary>
    /// ConnectorFilterCategory to string
    /// </summary>
    public class ToConnectorFilterCategoryEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorFilterCategory, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}