using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// CancellationSegmentDTO to CancellationSegment
    /// </summary>
    public class FromCancellationSegmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CancellationSegmentDTO, CancellationSegment>().ForMember(dest => dest.CancellationReason,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapCancellationReason(x.CancellationReason)))
                .IgnoreAllNonExisting();
        }
    }
}