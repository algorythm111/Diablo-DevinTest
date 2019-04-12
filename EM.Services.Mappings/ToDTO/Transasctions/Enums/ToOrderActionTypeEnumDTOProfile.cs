using AutoMapper;
using EM.BusinessLogic.Transactions.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Transasctions.Enums
{
    /// <summary>
    /// OrderActionType to string
    /// </summary>
    public class ToOrderActionTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<OrderActionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}