using AutoMapper;
using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.DTO.Accounting.PeriodsEndClose;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// FiscalPeriodCode to FiscalPeriodDTO
    /// </summary>
    public class ToPeriodEndCloseDtoProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeriodEndClose, PeriodEndCloseDto>();
        }
    }
}