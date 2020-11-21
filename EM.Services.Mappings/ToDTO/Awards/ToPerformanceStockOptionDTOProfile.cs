using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// PerformanceStockOption to PerformanceStockOptionDTO
    /// </summary>
    public class ToPerformanceStockOptionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceStockOption, PerformanceStockOptionDTO>();
        }
    }
}