using AutoMapper;
using EM.DTO.Reports;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToReportResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportResult, ReportResultDTO>().IgnoreAllNonExisting();
        }
    }
}