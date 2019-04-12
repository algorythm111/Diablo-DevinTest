using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPayrollElectionHistoryShallow to ESPPPayrollElectionHistoryShallowDTO
    /// </summary>
    public class ToESPPPayrollElectionHistoryShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPayrollElectionHistoryShallow, ESPPPayrollElectionHistoryShallowDTO>();
        }
    }
}