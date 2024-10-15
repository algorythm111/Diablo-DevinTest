using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Connectors
{
    /// <summary>
    /// ConnectorRelationship to ConnectorRelationshipDTO
    /// </summary>
    public class ToConnectorRelationshipDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ConnectorRelationship, ConnectorRelationshipDTO>()
                .IgnoreAllNonExisting()
                .ForMember(dest => dest.Id,
                    opt => opt.MapFrom(src => src.Id.ToInt()));
        }
    }
}