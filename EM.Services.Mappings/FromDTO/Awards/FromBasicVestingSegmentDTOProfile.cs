using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromBasicVestingSegmentDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BasicVestingSegmentDTO, BasicVestingSegment>();
        }
    }
}
