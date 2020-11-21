using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// PeerGroupTickerPrice to PeerGroupTickerPriceDTO
    /// </summary>
    public class ToPeerGroupTickerPriceDTOProfile : Profile
    {
        /// <summary>
        /// Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeerGroupTickerPrice, PeerGroupTickerPriceDTO>();
        }
    }
}