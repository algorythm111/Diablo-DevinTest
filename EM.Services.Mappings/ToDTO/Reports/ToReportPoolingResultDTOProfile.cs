using AutoMapper;
using EM.DTO.Reports;
using EM.Utilities.Extensions;
using EM.BusinessLogic.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Reports
{

    //Added by Shravan 5-dec-2018 for interactive report 
    /// <summary>
    /// Automapper configuration
    /// </summary>
    public class ToReportPoolingResultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Document, ReportPoolingResultDTO>().IgnoreAllNonExisting();
        }
    }

}