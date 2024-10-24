using AutoMapper;
using EM.BusinessLogic.Taxes.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxPaymentMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}