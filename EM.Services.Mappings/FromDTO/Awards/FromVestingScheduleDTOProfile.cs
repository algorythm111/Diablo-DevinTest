using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// VestingScheduleDTO to VestingSchedule
    /// </summary>
    public class FromVestingScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<VestingScheduleDTO, VestingSchedule>()
                .ForMember(dest => dest.GrantType,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapVestGrantType(x.GrantType)))
                .IgnoreAllNonExisting();
        }
    }
}