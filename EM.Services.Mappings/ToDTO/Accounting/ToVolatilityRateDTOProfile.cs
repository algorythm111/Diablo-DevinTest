using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// VolatilityRate to VolatilityRateDTO
    /// </summary>
    public class ToVolatilityRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<VolatilityRate, VolatilityRateDTO>();
        }
    }
}