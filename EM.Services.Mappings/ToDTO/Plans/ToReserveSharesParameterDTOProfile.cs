using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Plans
{
    /// <summary>
    /// ReserveSharesParameter to ReserveSharesParameterDTO
    /// </summary>
    public class ToReserveSharesParameterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReserveSharesParameter, ReserveSharesParameterDTO>();
        }
    }
}