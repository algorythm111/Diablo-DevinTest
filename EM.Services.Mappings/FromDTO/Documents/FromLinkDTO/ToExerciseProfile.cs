using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToExerciseProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, ExerciseLink>()
                .ForMember(dest => dest.ExerciseId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
