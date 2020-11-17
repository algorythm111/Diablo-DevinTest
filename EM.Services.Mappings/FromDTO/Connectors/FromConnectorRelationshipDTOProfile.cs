using AutoMapper;
using EM.BusinessLogic.Connectors;
using EM.DTO.Connectors;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Connectors
{
    /// <summary>
    /// ConnectorRelationshipDTO to ConnectorRelationship
    /// </summary>
    public class FromConnectorRelationshipDTOProfile : Profile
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
                    opt => opt.MapFrom(src => src.Id.ToDecimal()));
        }
    }
}