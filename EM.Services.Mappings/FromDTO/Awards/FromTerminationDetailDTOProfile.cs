using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;
using EM.DTO.Awards;
using EM.DTO.Lookup;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromTerminationDetailDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TerminationDetailDTO, TerminationDetail>()
                .ForMember(dest => dest.TerminationAction, opt =>
                    opt.MapFrom(src =>
                        src.TerminationAction == "A" ? ComplexTerminationAction.Accelerate :
                        src.TerminationAction == "V" ? ComplexTerminationAction.ContinueVest :
                        src.TerminationAction == "F" ? ComplexTerminationAction.Forfeit :
                        src.TerminationAction == "7" ? ComplexTerminationAction.Prorate :
                        src.TerminationAction == "C" ? ComplexTerminationAction.Cancel :
                        (ComplexTerminationAction?)null
                    ))

                .ForMember(dest => dest.TerminationReason, opt =>
                {
                    opt.Condition(src => src.TerminationReason != null);
                    opt.MapFrom(src => new LookupValueDomain
                    {
                        Id = src.TerminationReason.Id,
                        Value = src.TerminationReason.Value,
                        Description = src.TerminationReason.Description,
                        ParentLookupValue = src.TerminationReason.ParentLookupValue != null
                            ? new LookupValueDomain
                            {
                                Id = src.TerminationReason.ParentLookupValue.Id,
                                Value = src.TerminationReason.ParentLookupValue.Value,
                                Description = src.TerminationReason.ParentLookupValue.Description
                            }
                            : null
                    });
                });
        }
    }
}
