using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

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
        protected override void Configure()
        {
            Mapper.CreateMap<StockOptionCancellation, StockOptionCancellationDTO>();
        }
    }
}