using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    public class FromESPPTransactionsMoneyAmountDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPTransactionsMoneyAmountDTO, ESPPTransactionsMoneyAmount>()
                .ForMember(dest => dest.EventTypeDesc, src => src.ResolveUsing(x => ReverseESPPEnumMapping.MapESPPEmployeeTransactionType(x.EventTypeDesc)));
        }
    }
}