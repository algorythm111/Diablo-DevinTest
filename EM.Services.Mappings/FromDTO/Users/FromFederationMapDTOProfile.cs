using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// FederationMapDTO to FederationMap
    /// </summary>
    public class FromFederationMapDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FederationMapDTO, FederationMap>()
                .ForMember(dest => dest.MapFieldType,
                    src => src.ResolveUsing(x =>
                        ReverseUserManagementEnumMapping.MapSsoFederationMapFieldType(x.MapFieldType)))
                .IgnoreAllNonExisting();
        }
    }
}