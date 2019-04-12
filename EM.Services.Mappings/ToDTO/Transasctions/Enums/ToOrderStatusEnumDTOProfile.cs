using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Transasctions.Enums
{
    /// <summary>
    /// OrderStatus to string
    /// </summary>
    public class ToOrderStatusEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<OrderStatus, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}