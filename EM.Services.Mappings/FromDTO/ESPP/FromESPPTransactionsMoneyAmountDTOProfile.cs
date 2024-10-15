using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    public class FromESPPTransactionsMoneyAmountDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPTransactionsMoneyAmountDTO, ESPPTransactionsMoneyAmount>()
                .ForMember(dest => dest.EventTypeDesc, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEmployeeTransactionType(x.EventTypeDesc)));
        }
    }
}