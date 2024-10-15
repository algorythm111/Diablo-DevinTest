using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPEmployeeTansactionShallow to ESPPEmployeeTansactionShallowDTO
    /// </summary>
    public class ToESPPEmployeeTransactionShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPEmployeeTransactionShallow, ESPPEmployeeTransactionShallowDTO>();
        }
    }
}