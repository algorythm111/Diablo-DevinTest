using AutoMapper;
using EM.BusinessLogic.Accounting.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Accounting.Enums
{
    /// <summary>
    /// PerformanceFlagType to string
    /// </summary>
    public class ToPerformanceFlagTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceFlagType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}