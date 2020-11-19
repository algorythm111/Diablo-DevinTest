using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RSSalesConfirmationDTO, RSSalesConfirmation>();
        }

    }
}
