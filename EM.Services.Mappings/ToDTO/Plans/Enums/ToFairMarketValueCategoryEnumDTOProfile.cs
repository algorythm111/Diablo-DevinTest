using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// FairMarketValueCategory to string
    /// </summary>
    public class ToFairMarketValueCategoryEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<FairMarketValueCategory, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}