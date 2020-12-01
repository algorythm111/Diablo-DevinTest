using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using NewRelic.Api.Agent;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Advisor, AdvisorDTO>();
        }
    }
}