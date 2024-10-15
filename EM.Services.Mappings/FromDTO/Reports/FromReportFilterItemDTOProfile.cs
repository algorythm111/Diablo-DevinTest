using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using EM.Services.Helpers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// Automapper
    /// </summary>
    public class FromReportFilterItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReportFilterItemDTO, ReportFilterItem>()
                .ForMember( dest => dest.Id , src => src.ResolveUsing( x => MappingResolver.SanitizeInput( x.Id ) ) )
                .ForMember( dest => dest.Value , src => src.ResolveUsing( x => MappingResolver.SanitizeInput( x.Value ) ) );
        }
    }
}