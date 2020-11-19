using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxEntityRateDTO to TaxEntityRate
    /// </summary>
    public class FromTaxEntityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxEntityRateDTO, TaxEntityRate>().IgnoreAllNonExisting();
        }
    }
}