using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// VolatilityCalculationFrequency to string
    /// </summary>
    public class ToVolatilityCalculationFrequencyEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<VolatilityCalculationFrequency, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}