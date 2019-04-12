using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ESPPPurchasePriceBasis to string
    /// </summary>
    public class ToESPPPurchasePriceBasisEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPurchasePriceBasis, string>().ConvertUsing(src => src.GetDescription());
        }


    }
}
