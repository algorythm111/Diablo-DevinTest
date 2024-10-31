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
    public class FromReportFilterDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFilterDTO, ReportFilter>()
            .ForMember( dest => dest.FilterType , src => src.ResolveUsing( x => ReverseReportEnumMapping.MapFilterType( MappingResolver.SanitizeInput( x.FilterType ) ) ) )
            .ForMember( dest => dest.FilterCode , src => src.ResolveUsing( x => MappingResolver.SanitizeInput( x.FilterCode ) ) )
            .ForMember( dest => dest.GridHeader , src => src.ResolveUsing( x => MappingResolver.SanitizeInput( x.GridHeader ) ) )
            .IgnoreAllNonExisting();
        }
    }
}