using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromBatchReportQueueEntryDTOProfile : Profile
    {
        /// <summary>
        /// Override mappings
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportQueueEntryDTO, BatchReportQueueEntry>();
        }
    }
}