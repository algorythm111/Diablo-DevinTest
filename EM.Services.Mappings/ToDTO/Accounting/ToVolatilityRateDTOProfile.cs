using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// VolatilityRate to VolatilityRateDTO
    /// </summary>
    public class ToVolatilityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VolatilityRate, VolatilityRateDTO>()
                .ForMember(dest => dest.AccountingStandard, opt =>
                    opt.MapFrom(src => MappingResolver.MapAccountingStandardCharToString(src.AccountingStandard)));
        }
    }
}