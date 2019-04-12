using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class ToBatchScheduleEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BatchScheduleEvent, BatchScheduleEventDTO>();
        }
    }
}
