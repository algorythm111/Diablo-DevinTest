using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToSecurityIssueLinkProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, SecurityIssueLink>()
                .ForMember(dest => dest.SecurityIssueId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
