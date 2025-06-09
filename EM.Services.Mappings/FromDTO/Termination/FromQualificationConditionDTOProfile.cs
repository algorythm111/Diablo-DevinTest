using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromQualificationConditionDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<QualificationConditionDTO, QualificationCondition>();
        }
    }
}