using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPayrollElectionShallow to ESPPPayrollElectionShallowDTO
    /// </summary>
    public class ToESPPPayrollElectionShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPayrollElectionShallow, ESPPPayrollElectionShallowDTO>();
        }
    }
}