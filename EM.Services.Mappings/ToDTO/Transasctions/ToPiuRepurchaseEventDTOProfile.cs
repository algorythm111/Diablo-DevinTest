using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// PiuRepurchaseEvent to PiuRepurchaseEventDTO
    /// </summary>
    public class ToPiuRepurchaseEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PiuRepurchaseEvent, PiuRepurchaseEventDTO>();
        }
    }
}