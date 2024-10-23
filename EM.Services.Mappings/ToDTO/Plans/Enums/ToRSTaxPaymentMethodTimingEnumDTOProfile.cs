using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// RSTaxPaymentMethodTiming to string
    /// </summary>
    public class ToRSTaxPaymentMethodTimingEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RSTaxPaymentMethodTiming, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}