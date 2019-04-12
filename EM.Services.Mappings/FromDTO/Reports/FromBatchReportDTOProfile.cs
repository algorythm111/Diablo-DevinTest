using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Reports
{ 
    /// <summary>
    /// 
    /// </summary>
    public class FromBatchReportDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportDTO, BatchReport>().IgnoreAllNonExisting();
        }
    }
}