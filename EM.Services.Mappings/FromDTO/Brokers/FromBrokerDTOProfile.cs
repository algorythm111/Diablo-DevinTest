using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Brokers
{
    /// <summary>
    /// -
    /// </summary>
    public class FromBrokerDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BrokerDTO, Broker>().IgnoreAllNonExisting();
        }
    }
}