using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPVolatilityRateDTO to ESPPVolatilityRate
    /// </summary>
    public class FromESPPEquityholderPayrollDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEquityholderPayrollDataDTO, ESPPEquityholderPayrollData>()
                .ForMember(dest => dest.PayPeriodFrequency, src => src.ResolveUsing(x=> ReverseESPPEnumMapping.MapEsppPayPeriodFrequency(x.PayPeriodFrequency)));
        }
    }
}