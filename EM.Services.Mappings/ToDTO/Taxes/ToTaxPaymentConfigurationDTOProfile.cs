using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxPaymentConfiguration to TaxPaymentConfigurationDTO
    /// </summary>
    public class ToTaxPaymentConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxPaymentConfiguration, TaxPaymentConfigurationDTO>();
        }
    }
}