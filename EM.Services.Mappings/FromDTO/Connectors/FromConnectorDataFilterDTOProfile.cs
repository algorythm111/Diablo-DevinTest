using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// ConnectorDataFilterDTO to ConnectorDataFilter
    /// </summary>
    public class FromConnectorDataFilterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorDataFilterDTO, ConnectorDataFilter>()
                .ForMember(dest => dest.FilterType, src => src.ResolveUsing(x => ReverseConnectorEnumMapping.MapFilterType(x.FilterType)))
                .ForMember(dest => dest.FilterCategory, src => src.ResolveUsing(x => ReverseConnectorEnumMapping.MapFilterCategory(x.FilterCategory)))
                .IgnoreAllNonExisting();
        }
    }
}