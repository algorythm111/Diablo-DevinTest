using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToBatchReportScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportSchedule, BatchReportScheduleDTO>();
        }
    }
}