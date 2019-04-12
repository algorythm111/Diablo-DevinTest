using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;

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
        protected override void Configure()
        {
            Mapper.CreateMap<TaxableEvent, TaxableEventDTO>();
        }
    }
}