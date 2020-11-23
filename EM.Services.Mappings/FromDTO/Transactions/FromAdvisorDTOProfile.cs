using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// From AdvisorDTO to Advisor
    /// </summary>
    public class FromAdvisorDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AdvisorDTO, Advisor>();
        }
    }
}