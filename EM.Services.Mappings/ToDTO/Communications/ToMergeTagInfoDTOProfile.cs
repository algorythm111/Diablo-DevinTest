using AutoMapper;
using EM.BusinessLogic.Merge;
using EM.DTO.Communications;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Communications
{
    public class ToMergeTagInfoDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<MergeTagInfo, MergeTagInfoDTO>();
        }
    }
}
