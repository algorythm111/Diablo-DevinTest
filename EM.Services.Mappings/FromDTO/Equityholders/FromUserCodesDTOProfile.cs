using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// UserCodesDTO to UserCodes
    /// </summary>
    public class FromUserCodesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserCodesDTO, UserCodes>();
        }
    }
}