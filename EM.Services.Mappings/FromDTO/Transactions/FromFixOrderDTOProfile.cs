using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// FixOrderDTO to FixOrder
    /// </summary>
    public class FromFixOrderDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FixOrderDTO, FixOrder>()
                .ForMember(dest => dest.OrderType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapOrderType(x.OrderType)))
                .IgnoreAllNonExisting();
        }
    }
}