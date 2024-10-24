using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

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
