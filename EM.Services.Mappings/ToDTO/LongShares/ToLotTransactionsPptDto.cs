using AutoMapper;
using EM.BusinessLogic.LongShares;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLotTransactionsPptDto : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LotTransactionDetails, LotTransactionDetailsPptDto>();
        }
    }
}
