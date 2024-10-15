using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToPlanLinkProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, PlanLink>()
                .ForMember(dest => dest.StockOptionPlanId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
