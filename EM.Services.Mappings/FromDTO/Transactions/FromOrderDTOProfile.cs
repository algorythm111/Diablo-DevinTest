using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Taxes;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// OrderDTO to Order
    /// </summary>
    public class FromOrderDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OrderDTO, Order>()
                .ForMember(dest => dest.OrderActionType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapOrderActionType(x.OrderActionType)))
                .ForMember(dest => dest.OrderStatus, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapOrderStatus(x.OrderStatus)))
                .ForMember(dest => dest.OrderCancellationReason, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapOrderCancellationReason(x.OrderCancellationReason)))
                .ForMember(dest => dest.AwardPaymentMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardPaymentMethod(x.AwardPaymentMethod)))
                .ForMember(dest => dest.TaxPaymentMethod, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethod(x.TaxPaymentMethod)))
                .ForMember(dest => dest.ShareElectionMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapShareElectionMethod(x.ShareElectionMethod)))
                .ForMember(dest => dest.TransactionType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTransactionType(x.TransactionType)))
                .IgnoreAllNonExisting();
        }
    }
}