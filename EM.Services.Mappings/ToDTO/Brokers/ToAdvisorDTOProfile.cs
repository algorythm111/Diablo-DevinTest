using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    /// <summary>
    /// Advisor to AdvisorDTO
    /// </summary>
    public class ToAdvisorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<Advisor, AdvisorDTO>();
        }
    }
}