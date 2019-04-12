using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// EquityHolderOptions to EquityHolderOptionsDTO
    /// </summary>
    public class ToEquityHolderOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderOptions, EquityHolderOptionsDTO>();
        }
    }
}