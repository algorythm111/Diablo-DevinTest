using System.Linq;
using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToQualificationConditionDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<QualificationCondition, QualificationConditionDTO>()
                .ForMember(x => x.FuncArguments, o => o.Condition(x => x.FuncArguments.Any()));
        }
    }
}