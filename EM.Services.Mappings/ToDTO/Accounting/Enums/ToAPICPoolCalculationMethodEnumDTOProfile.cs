using AutoMapper;
using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// APICPoolCalculationMethod to string
    /// </summary>
    public class ToAPICPoolCalculationMethodEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<APICPoolCalculationMethod, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}