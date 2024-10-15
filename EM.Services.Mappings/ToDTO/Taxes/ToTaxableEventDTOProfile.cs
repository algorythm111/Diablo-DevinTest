using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxableEvent to TaxableEventDTO
    /// </summary>
    public class ToTaxableEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxableEvent, TaxableEventDTO>();
        }
    }
}