using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToDistributionGroupLinkProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, DistributionGroupLink>()
                .ForMember(dest => dest.DistributionGroupId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
