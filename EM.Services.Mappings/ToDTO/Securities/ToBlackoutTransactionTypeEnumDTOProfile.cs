using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Securities
{
    public class ToBlackoutTransactionTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BlackoutTransactionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}
