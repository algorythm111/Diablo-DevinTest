using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;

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
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderBrokerDataDTO, EquityHolderBrokerData>();
        }
    }
}