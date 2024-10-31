using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxItemRate to TaxItemRateDTO
    /// </summary>
    public class ToTaxItemRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxItemRate, TaxItemRateDTO>();
        }
    }
}