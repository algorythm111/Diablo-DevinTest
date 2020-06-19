using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.LongShares;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToUtxLongSharesTransactionPptDto : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<UtxLongSharesTransaction, UtxLongSharesTransactionPptDto>()
                .ForMember(dto => dto.TransactionType,
                    config => config.ResolveUsing(order => order.GetTransactionTypeString()))
                .ForMember(dto => dto.TransactionStatus,
                    config => config.ResolveUsing(order => order.GetTransactionStatusString()))
                .ForMember(dto => dto.OrderStatus,
                    config => config.ResolveUsing(order => order.GetOrderStatusString()))
                .ForMember(dto => dto.OrderType,
                    config => config.ResolveUsing(order => order.GetOrderTypeString()));
        }
    }
}
