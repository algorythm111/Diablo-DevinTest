using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromBasicVestingSegmentDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<BasicVestingSegmentDTO, BasicVestingSegment>();
        }
    }
}
