using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Accounting
{
    /// <summary>
    /// ExpectedPerformanceFactor to ExpectedPerformanceFactorDTO
    /// </summary>
    public class ToExpectedPerformanceFactorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExpectedPerformanceFactor, ExpectedPerformanceFactorDTO>();
        }
    }
}