using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToBatchReportEntryDTOProfile : Profile
    {
        /// <summary>
        /// automapper configure
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportEntry, BatchReportEntryDTO>();
        }
    }
}