using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToQualificationDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Qualification, QualificationDTO>();
        }
    }
}