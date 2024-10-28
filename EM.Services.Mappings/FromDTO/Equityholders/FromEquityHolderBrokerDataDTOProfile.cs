using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    /// <summary>
    /// EquityHolderBrokerDataDTO to EquityHolderBrokerData
    /// </summary>
    public class FromEquityHolderBrokerDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderBrokerDataDTO, EquityHolderBrokerData>();
        }
    }
}