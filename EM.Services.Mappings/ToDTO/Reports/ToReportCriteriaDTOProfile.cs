using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// ReportCriteria to ReportCriteriaDTO
    /// </summary>
    public class ToReportCriteriaDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportCriteria, ReportCriteriaDTO>();
        }
    }
}