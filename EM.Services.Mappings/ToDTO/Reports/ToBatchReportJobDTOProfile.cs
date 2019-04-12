using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// BatchReportJob to BatchReportJobDTO
    /// </summary>
    public class ToBatchReportJobDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportJob, BatchReportJobDTO>();
        }
    }
}