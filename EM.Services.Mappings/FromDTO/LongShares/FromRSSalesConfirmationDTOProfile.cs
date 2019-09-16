using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// RSSalesConfirmationDTO to RSSalesConfirmation
    /// </summary>
    public class FromRSSalesConfirmationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationDTO, RSSalesConfirmation>();
        }

    }
}
