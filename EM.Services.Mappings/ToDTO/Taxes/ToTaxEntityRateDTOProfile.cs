using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxEntityRate, TaxEntityRateDTO>().IgnoreAllNonExisting();
        }
    }
}