using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Services.Mappings.FromDTO.Companies;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<BrokerDTO, Broker>().IgnoreAllNonExisting();
        }
    }
}