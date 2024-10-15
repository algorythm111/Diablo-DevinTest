using AutoMapper;
using EM.BusinessLogic.LongShares;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongSharesLotPptDtoProfile: Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LongSharesLot, LongSharesLotPptDto>();
        }
    }
}
