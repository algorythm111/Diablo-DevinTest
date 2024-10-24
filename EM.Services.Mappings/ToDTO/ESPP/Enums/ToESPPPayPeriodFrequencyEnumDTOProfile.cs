using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{    /// <summary>
     /// ESPPPayPeriodFrequency to string
     /// </summary>
    public class ToESPPPayPeriodFrequencyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEquityholderPayPeriod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}