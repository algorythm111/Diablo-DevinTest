using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using Datadog.Trace.Annotations;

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