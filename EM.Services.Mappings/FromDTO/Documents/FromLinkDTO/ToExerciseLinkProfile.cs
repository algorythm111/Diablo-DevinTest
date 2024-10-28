using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToExerciseLinkProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, ExerciseLink>()
                .ForMember(dest => dest.ExerciseId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
