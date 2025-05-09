using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.PourOver;
using EM.DTO.PourOver;

namespace EM.Services.Mappings.ToDTO.PourOver
{
    public class ToPourOverActivityType : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PourOverActivityTypeResult, PourOverActivityTypeDto>();
        }
    }
}
