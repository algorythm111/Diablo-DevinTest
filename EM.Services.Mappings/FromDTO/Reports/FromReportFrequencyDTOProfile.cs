using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// ReportFrequencyDTO to ReportFrequency
    /// </summary>
    public class FromReportFrequencyDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFrequencyDTO, ReportFrequency>();
        }
    }
}