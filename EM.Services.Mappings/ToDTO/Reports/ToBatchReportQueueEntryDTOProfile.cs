using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToBatchReportQueueEntryDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configure
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportQueueEntry, BatchReportQueueEntryDTO>();
        }
    }
}