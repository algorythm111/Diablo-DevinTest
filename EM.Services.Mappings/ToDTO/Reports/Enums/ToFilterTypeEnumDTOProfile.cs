using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// FilterType to string
    /// </summary>
    public class ToFilterTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FilterType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}