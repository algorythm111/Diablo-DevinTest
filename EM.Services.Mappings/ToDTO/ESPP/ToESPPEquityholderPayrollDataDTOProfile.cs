using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEquityholderPayrollData to ESPPEquityholderPayrollDataDTO
    /// </summary>
    public class ToESPPEquityholderPayrollDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEquityholderPayrollData, ESPPEquityholderPayrollDataDTO>();
        }
    }
}