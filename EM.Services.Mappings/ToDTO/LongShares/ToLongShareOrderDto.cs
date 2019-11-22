using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using EM.Entities.Helpers;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongShareOrderDto : Profile
    {
        private static readonly LongSharesEnumTranslator _lsEnumTranslator = new LongSharesEnumTranslator();
        private static readonly TransactionEnumTranslator _transactionEnumTranslator = new TransactionEnumTranslator();

        protected override void Configure()
        {
            Mapper.CreateMap<LongShareOrder, LongShareOrderDto>()
                .ForMember(dto => dto.OrderStatus,
                    config => config.ResolveUsing(order => _transactionEnumTranslator.TranslateOrderStatus(order.OrderStatus)))
                .ForMember(dto => dto.OrderType,
                    config => config.ResolveUsing(order => _transactionEnumTranslator.TranslateOrderActionType(order.OrderType)))
                .ForMember(dto => dto.TransactionStatus,
                    config => config.ResolveUsing(order => _lsEnumTranslator.TranslateLSTransactionStatus(order.TransactionStatus)));
        }
    }
}