using AutoMapper;
using EM.DTO.Brokers;
using EM.BusinessLogic.Brokers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    /// <summary>
    /// Broker to BrokerDTO
    /// </summary>
    public class ToBrokerDTOProfile : Profile
    {
        /// <summary>
        /// Automapper Config
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Broker, BrokerDTO>().IgnoreAllNonExisting();
        }
    }
}