using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{    /// <summary>
     /// ESPPPayPeriodFrequency to string
     /// </summary>
    public class ToESPPPayPeriodFrequencyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEquityholderPayPeriod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}