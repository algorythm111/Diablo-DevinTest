using AutoMapper;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.DTO.Accounting.PerformanceFactors;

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
        protected override void Configure()
        {
            Mapper.CreateMap<ExpectedPerformanceFactor, ExpectedPerformanceFactorDTO>();
        }
    }
}