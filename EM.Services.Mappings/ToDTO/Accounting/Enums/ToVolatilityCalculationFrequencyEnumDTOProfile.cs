using AutoMapper;
using EM.BusinessLogic.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VolatilityCalculationFrequency, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}