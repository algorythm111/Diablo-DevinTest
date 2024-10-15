using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using EM.Entities.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongShareOrderDto : Profile
    {
        private static readonly TransactionEnumTranslator _transactionEnumTranslator = new TransactionEnumTranslator();

        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LongShareOrder, LongShareOrderDto>()
                .ForMember(dto => dto.OrderStatus,
                    config => config.ResolveUsing(order => order.GetOrderStatusForDisplay()))
                .ForMember(dto => dto.OrderType,
                    config => config.ResolveUsing(order => order.GetOrderTypeForDisplay()));
        }
    }
}