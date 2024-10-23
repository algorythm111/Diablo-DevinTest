using AutoMapper;
using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.DTO.Accounting.PeriodsEndClose;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// FiscalPeriodDTO to FiscalPeriodCode
    /// </summary>
    public class FromPeriodEndCloseDtoProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PeriodEndCloseDto, PeriodEndClose>().IgnoreAllNonExisting();
        }
    }
}