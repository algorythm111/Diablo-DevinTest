using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// ProcessPerformanceAwardOptions to ProcessPerformanceAwardOptionsDTO
    /// </summary>
    public class ToProcessPerformanceAwardOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ProcessPerformanceAwardOptions, ProcessPerformanceAwardOptionsDTO>();
        }
    }
}