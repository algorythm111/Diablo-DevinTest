using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEquityholderPayrollDataShallow to ESPPEquityholderPayrollDataShallowDTO
    /// </summary>
    public class ToESPPEquityholderPayrollDataShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEquityholderPayrollDataShallow, ESPPEquityholderPayrollDataShallowDTO>();
        }
    }
}