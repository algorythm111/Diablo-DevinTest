using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.PourOver;
using EM.DTO.PourOver;

namespace EM.Services.Mappings.FromDTO.PourOver
{
    public class FromPourOverCreateDto : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PourOverCreateDto, PourOverToCreate>();
        }
    }
}
