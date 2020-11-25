using AutoMapper;
using EM.BusinessLogic.LongShares;
using EM.DTO.Transactions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// LongSharesLotDetail to LongSharesLotDetailDTO
    /// </summary>
    public class ToLongSharesLotDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesLotDetail, LongSharesLotDetailDTO>();
        }
    }
}