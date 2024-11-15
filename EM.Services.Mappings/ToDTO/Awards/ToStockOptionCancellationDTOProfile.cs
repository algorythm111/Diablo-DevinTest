using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// StockOptionCancellation to StockOptionCancellationDTO
    /// </summary>
    public class ToStockOptionCancellationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockOptionCancellation, StockOptionCancellationDTO>();
        }
    }
}