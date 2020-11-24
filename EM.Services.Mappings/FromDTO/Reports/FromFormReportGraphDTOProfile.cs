using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// ReportAudienceDTO to ReportAudience
    /// </summary>
    public class FromFormReportGraphDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FormReportGraphDTO, FormReportGraph>();
        }
    }
}