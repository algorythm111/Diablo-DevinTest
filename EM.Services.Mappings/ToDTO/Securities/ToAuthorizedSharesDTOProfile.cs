using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// AuthorizedShares to AuthorizedSharesDTO
    /// </summary>
    public class ToAuthorizedSharesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuthorizedShares, AuthorizedSharesDTO>();
        }
    }
}