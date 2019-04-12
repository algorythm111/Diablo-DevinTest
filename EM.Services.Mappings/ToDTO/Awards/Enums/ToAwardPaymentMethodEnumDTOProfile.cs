using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// AwardPaymentMethod to string
    /// </summary>
    public class ToAwardPaymentMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<AwardPaymentMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}