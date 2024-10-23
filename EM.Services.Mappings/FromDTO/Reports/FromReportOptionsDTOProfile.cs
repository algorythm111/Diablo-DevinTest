using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// ReportOptionsDTO to ReportOptions
    /// </summary>
    public class FromReportOptionsDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportOptionsDTO, ReportOptions>();
        }
    }
}