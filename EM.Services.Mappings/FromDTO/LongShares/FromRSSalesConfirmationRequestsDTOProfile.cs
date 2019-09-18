using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// RSSalesConfirmationRequestsDTO to RSSalesConfirmationRequests
    /// </summary>
    public class FromRSSalesConfirmationRequestsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationRequestsDTO, RSSalesConfirmationRequests>();
        }
    }
}
