using AutoMapper;
using EM.DTO.Reports;
using EM.Entities.Results;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Reports
{
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToReportResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReportResult, ReportResultDTO>().IgnoreAllNonExisting();
        }
    }
}