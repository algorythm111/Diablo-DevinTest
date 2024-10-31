using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    /// <summary>
    /// Broker Schedule DTO Profile
    /// </summary>
    public class ToScheduleDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Schedule, ScheduleDTO>()
                .IgnoreAllNonExisting()
                .ForMember(dest => dest.Window,
                           opt => opt.MapFrom(src =>
                               $"01/01/1990 {src.StartTime ?? "00:00"}:00".ToDateTime().ToString("hh:mm tt") + 
                               " - " +
                               (src.EndTime != null ? $"01/01/1990 {src.EndTime ?? "00:00"}:00".ToDateTime().ToString("hh:mm tt") : string.Empty)));
        }
    }
}