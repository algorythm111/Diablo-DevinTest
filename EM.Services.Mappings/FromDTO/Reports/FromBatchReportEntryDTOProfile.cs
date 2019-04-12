using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromBatchReportEntryDTOProfile : Profile
    {
        /// <summary>
        /// automapper configure
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportEntryDTO, BatchReportEntry>();
        }
    }
}