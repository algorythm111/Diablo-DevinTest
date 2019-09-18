using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    /// <summary>
    /// RSSalesConfirmationResponse to RSSalesConfirmationResponseDTO
    /// </summary
    public class ToRSSalesConfirmationResponseDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationResponse, RSSalesConfirmationResponseDTO>();
        }
    }
}
