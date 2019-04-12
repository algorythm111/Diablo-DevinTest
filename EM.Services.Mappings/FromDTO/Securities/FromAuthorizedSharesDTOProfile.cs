using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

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
        protected override void Configure()
        {
            Mapper.CreateMap<AuthorizedSharesDTO, AuthorizedShares>();
        }
    }
}