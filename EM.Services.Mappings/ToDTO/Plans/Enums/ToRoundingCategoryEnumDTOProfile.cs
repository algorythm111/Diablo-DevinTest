using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Plans.Enums
{
    /// <summary>
    /// RoundingCategory to string
    /// </summary>
    public class ToRoundingCategoryEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<RoundingCategory, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}