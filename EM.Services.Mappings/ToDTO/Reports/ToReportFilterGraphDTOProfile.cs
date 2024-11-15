using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// ReportFilterGraph to ReportFilterGraphDTO
    /// </summary>
    public class ToReportFilterGraphDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFilterGraph, ReportFilterGraphDTO>();
        }
    }
}