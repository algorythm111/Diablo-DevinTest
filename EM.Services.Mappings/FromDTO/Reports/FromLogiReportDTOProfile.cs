using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// Report to ReportDTO
    /// </summary>
    public class FromLogiReportDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LogiReportDTO, LogiReport>();
        }
    }
}