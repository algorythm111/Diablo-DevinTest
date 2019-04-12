using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// ReportFrequency to ReportFrequencyDTO
    /// </summary>
    public class ToReportFrequencyDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFrequency, ReportFrequencyDTO>();
        }
    }
}