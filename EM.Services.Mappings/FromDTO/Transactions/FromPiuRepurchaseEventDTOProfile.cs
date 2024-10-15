using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// PiuRepurchaseEventDTO to PiuRepurchaseEvent
    /// </summary>
    public class FromPiuRepurchaseEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PiuRepurchaseEventDTO, PiuRepurchaseEvent>()
                .ForMember(dest => dest.TransactionType,
                    src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTransactionType(x.TransactionType)))
                .Ignore(x => x.RestrictedAward).Ignore(x => x.EquityHolder).IgnoreAllNonExisting();
        }
    }
}