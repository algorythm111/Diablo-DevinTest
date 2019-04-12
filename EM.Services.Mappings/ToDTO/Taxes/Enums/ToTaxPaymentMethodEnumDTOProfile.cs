using AutoMapper;
using EM.BusinessLogic.Taxes.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Taxes.Enums
{
    /// <summary>
    /// TaxPaymentMethod to string
    /// </summary>
    public class ToTaxPaymentMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxPaymentMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}