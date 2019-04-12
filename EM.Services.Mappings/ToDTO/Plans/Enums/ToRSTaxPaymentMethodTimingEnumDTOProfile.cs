using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<RSTaxPaymentMethodTiming, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}