using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// Automapper
    /// </summary>
    public class ToReportSubcategoryDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration for ReportSubcategory
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportSubcategory, ReportSubcategoryDTO>();
        }
    }
}