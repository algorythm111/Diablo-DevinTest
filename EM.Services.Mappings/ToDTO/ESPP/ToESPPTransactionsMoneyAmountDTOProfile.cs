using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    public class ToESPPTransactionsMoneyAmountDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPTransactionsMoneyAmount, ESPPTransactionsMoneyAmountDTO >();
        }
    }
}