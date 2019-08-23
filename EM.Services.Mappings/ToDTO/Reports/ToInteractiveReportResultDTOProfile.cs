using AutoMapper;
using EM.DTO.Reports;
using EM.Entities.Results;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Reports
{

    //Added by Shravan 07-OCt-2018 for interactive report 
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToInteractiveReportResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ReportResult, InteractiveReportResultDTO>().IgnoreAllNonExisting();
        }
    }

}