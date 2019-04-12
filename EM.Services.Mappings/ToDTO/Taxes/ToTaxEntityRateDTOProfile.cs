using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// TaxEntityRate to TaxEntityRateDTO
    /// </summary>
    public class ToTaxEntityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TaxEntityRate, TaxEntityRateDTO>().IgnoreAllNonExisting();
        }
    }
}