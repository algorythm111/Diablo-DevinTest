using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// AuthorizedSharesDTO to AuthorizedShares
    /// </summary>
    public class FromAuthorizedSharesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AuthorizedSharesDTO, AuthorizedShares>();
        }
    }
}