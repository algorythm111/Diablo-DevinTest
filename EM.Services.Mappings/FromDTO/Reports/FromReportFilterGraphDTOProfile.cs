using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using EM.Utilities.Extensions;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromReportFilterGraphDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFilterGraphDTO, ReportFilterGraph>()
                .ForMember( dest => dest.ReportCode , src => src.ResolveUsing( x => MappingResolver.SanitizeInput( x.ReportCode ) ) )
                .ForMember( dest => dest.EmailAddress , src => src.ResolveUsing( x => MappingResolver.SanitizeInput( x.EmailAddress ) ) )
                .IgnoreAllNonExisting();
        }
    }
}