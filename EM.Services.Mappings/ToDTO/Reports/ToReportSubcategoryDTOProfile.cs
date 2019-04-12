using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// Automapper
    /// </summary>
    public class ToReportSubcategoryDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration for ReportSubcategory
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReportSubcategory, ReportSubcategoryDTO>();
        }
    }
}