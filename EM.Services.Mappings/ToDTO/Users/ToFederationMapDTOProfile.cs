using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// FederationMap to FederationMapDTO
    /// </summary>
    public class ToFederationMapDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FederationMap, FederationMapDTO>();
        }
    }
}