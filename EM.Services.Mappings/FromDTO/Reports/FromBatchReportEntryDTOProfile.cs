using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportEntryDTO, BatchReportEntry>();
        }
    }
}