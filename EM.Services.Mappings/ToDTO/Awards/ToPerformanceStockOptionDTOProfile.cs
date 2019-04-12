using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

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
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceStockOption, PerformanceStockOptionDTO>();
        }
    }
}