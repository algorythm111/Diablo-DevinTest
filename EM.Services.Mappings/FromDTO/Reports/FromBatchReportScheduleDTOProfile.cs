using AutoMapper;
using EM.BusinessLogic.Reports;
using EM.DTO.Reports;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Reports
{
    /// <summary>
    /// 
    /// </summary>
    public class FromBatchReportScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BatchReportScheduleDTO, BatchReportSchedule>()
            .ForMember(dest => dest.Frequency, src => src.ResolveUsing(x => ReverseReportEnumMapping.MapScheduleFrequency(x.Frequency)))
            .ForMember(dest => dest.Interval, src => src.ResolveUsing(x => ReverseReportEnumMapping.MapInterval(x.Interval)))
            .ForMember(dest => dest.FTPFlag, src => src.ResolveUsing(x => ReverseReportEnumMapping.MapFtpFlag(x.FTPFlag)))
            .ForMember(dest => dest.State, src => src.ResolveUsing(x => ReverseReportEnumMapping.MapState(x.State)))
            .ForMember(dest => dest.ExternalUserFlag, src => src.ResolveUsing(x => ReverseReportEnumMapping.MapExternalUserFlag(x.ExternalUserFlag)))
            .IgnoreAllNonExisting();
        }
    }
}