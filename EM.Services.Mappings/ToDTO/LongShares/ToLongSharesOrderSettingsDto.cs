using AutoMapper;
using EM.BusinessLogic.Orders;
using EM.DTO.LongShares;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.LongShares
{
    public class ToLongSharesOrderSettingsDto : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBroker, LongSharesOrderSettingsDto>();
        }
    }
}
