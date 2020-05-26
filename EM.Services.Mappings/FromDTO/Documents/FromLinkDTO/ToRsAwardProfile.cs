using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToRsAwardProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, RsAwardLink>()
                .ForMember(dest => dest.RsAwardId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
