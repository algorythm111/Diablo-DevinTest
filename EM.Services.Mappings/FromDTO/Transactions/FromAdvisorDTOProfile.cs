using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using Datadog.Trace.Annotations;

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