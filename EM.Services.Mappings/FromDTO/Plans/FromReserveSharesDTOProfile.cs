using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReserveSharesDTO, ReserveShares>();
        }
    }
}