using AutoMapper;
using EM.BusinessLogic.Companies.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Companies.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToMarketPriceEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<MarketPrice, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}