using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// automapper report column information
    /// </summary>
    public class ToReportColumnInformationDTOProfile : Profile
    {
        /// <summary>
        /// automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportColumnInformation, ReportColumnInformationDTO>();
        }
    }
}