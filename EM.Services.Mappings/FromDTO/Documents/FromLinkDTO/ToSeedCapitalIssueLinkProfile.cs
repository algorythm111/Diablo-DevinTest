using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToSeedCapitalIssueLinkProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, SeedCapitalIssueLink>()
                .ForMember(dest => dest.SeedCapitalIssuanceId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
