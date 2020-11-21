using AutoMapper;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.DTO.Accounting.ValuationAssumptions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// DividendRate to DividendRateDTO
    /// </summary>
    public class ToDividendRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<DividendRate, DividendRateDTO>();
        }
    }
}