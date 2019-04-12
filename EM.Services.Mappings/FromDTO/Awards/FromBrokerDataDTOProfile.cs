using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// BrokerDataDTO to BrokerData
    /// </summary>
    public class FromBrokerDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<BrokerDataDTO, BrokerData>();
        }
    }
}