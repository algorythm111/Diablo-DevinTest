using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// ReserveSharesDTO to ReserveShares
    /// </summary>
    public class FromReserveSharesDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReserveSharesDTO, ReserveShares>();
        }
    }
}