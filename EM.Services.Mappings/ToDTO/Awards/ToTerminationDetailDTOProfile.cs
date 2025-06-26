using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;
using EM.DTO.Awards;
using EM.DTO.Lookup;

namespace EM.Services.Mappings.ToDTO.Awards
{
    public class ToTerminationDetailDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationDetail, TerminationDetailDTO>()
                .ForMember(dest => dest.TerminationAction, opt =>
                    opt.MapFrom(src => src.TerminationAction.HasValue ? src.TerminationAction.Value.ToString() : null))
                .ForMember(dest => dest.TerminationReason, opt =>
                    opt.Condition(src => src.TerminationReason != null))
                .ForMember(dest => dest.TerminationReason, opt =>
                    opt.MapFrom(src => new LookupValueDTO
                    {
                        Id = src.TerminationReason.Id,
                        Value = src.TerminationReason.Value,
                        Description = src.TerminationReason.Description,
                        ParentLookupValue = src.TerminationReason.ParentLookupValue != null
                            ? new LookupValueDTO
                            {
                                Id = src.TerminationReason.ParentLookupValue.Id,
                                Value = src.TerminationReason.ParentLookupValue.Value,
                                Description = src.TerminationReason.ParentLookupValue.Description
                            }
                            : null
                    }));
        }
    }
}
