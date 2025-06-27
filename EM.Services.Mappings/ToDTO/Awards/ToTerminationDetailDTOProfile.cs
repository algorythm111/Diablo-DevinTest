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
            Mapper.CreateMap<TerminationDetail, TerminationDetailDTO>();
        }
    }
}
