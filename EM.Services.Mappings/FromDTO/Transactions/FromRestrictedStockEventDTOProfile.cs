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
    /// RestrictedStockEventDTO to RestrictedStockEvent
    /// </summary>
    public class FromRestrictedStockEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedStockEventDTO, RestrictedStockEvent>()
                .ForMember(dest => dest.TaxPaymentMethod, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethod(x.TaxPaymentMethod)))
                .ForMember(dest => dest.ShareElectionMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapShareElectionMethod(x.ShareElectionMethod)))
                .ForMember(dest => dest.TransactionType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTransactionType(x.TransactionType)))
                .ForMember(dest => dest.TaxEventType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTaxEventType(x.TaxEventType)))
                .Ignore(x=>x.RestrictedAward)
                .Ignore(x=>x.EquityHolder)
                .IgnoreAllNonExisting();
        }
    }
}