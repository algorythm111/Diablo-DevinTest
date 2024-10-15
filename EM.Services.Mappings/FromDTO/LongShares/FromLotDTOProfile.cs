using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.LongShares
{
    /// <summary>
    /// UpdateLotsDTO to UpdateLots
    /// </summary>
    public class FromLotDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LotDTO, Lot>();
        }

    }
}
