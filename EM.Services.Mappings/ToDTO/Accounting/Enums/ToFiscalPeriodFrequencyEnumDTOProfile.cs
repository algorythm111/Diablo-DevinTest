using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// FiscalPeriodFrequency to string
    /// </summary>
    public class ToFiscalPeriodFrequencyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FiscalPeriodFrequency, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}