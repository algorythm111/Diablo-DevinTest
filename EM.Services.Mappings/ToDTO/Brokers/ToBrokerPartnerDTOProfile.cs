using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    internal class ToBrokerPartnerDTOProfile : Profile
    {

        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BrokerPartner, BrokerPartnerDTO>().IgnoreAllNonExisting();
        }
    }
}
