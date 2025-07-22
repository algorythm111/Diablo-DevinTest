using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards
{
    public class ToAwardPlanDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardPlan, AwardPlanDTO>()
                .ForMember(dest => dest.EnableMergingAndAcquisation, opt =>
                {
                    opt.MapFrom(src => src.EnableMergingAndAcquisation.ToNullableBoolean() ?? false);
                });
        }
    }
}
