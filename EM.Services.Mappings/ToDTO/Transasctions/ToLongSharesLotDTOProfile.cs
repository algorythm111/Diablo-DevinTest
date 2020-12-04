using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// LongSharesLot to LongSharesLotDTO
    /// </summary>
    public class ToLongSharesLotDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesLot, LongSharesLotDTO>();
        }
    }
}