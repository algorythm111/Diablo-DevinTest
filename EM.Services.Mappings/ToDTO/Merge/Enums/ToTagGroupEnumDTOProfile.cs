using AutoMapper;
using EM.BusinessLogic.Merge;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Merge.Enums
{
    public class ToTagGroupEnumDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TagGroup, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}