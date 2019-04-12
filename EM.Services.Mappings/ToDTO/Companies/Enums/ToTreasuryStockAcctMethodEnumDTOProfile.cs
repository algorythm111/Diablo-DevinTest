using AutoMapper;
using EM.BusinessLogic.Companies.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Companies.Enums
{
    /// <summary>
    /// 
    /// </summary>
    public class ToTreasuryStockAcctMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<TreasuryStockAcctMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}