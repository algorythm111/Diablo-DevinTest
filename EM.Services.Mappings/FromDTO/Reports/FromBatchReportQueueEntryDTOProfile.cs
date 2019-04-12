using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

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
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportQueueEntryDTO, BatchReportQueueEntry>();
        }
    }
}