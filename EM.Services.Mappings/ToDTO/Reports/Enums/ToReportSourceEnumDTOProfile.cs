using AutoMapper;
using EM.BusinessLogic.Reports.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports.Enums
{
    /// <summary>
    /// ReportSource to string
    /// </summary>
    public class ToReportSourceEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportSource, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}