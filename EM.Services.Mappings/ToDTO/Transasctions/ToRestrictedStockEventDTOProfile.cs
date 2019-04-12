using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// RestrictedStockEvent to RestrictedStockEventDTO
    /// </summary>
    public class ToRestrictedStockEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RestrictedStockEvent, RestrictedStockEventDTO>();
        }
    }
}