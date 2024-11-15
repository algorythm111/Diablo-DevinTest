using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// ReportDTO to Report
    /// </summary>
    public class FromReportDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportDTO, Report>()
            .ForMember(dest => dest.ReportSource, src => src.ResolveUsing(x => ReverseReportEnumMapping.MapReportSource(x.ReportSource)))
            .IgnoreAllNonExisting();
        }
    }
}