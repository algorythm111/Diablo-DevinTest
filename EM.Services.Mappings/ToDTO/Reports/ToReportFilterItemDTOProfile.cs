using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// ReportFilterItem to ReportFilterItemDTO
    /// </summary>
    public class ToReportFilterItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFilterItem, ReportFilterItemDTO>();
        }
    }
}