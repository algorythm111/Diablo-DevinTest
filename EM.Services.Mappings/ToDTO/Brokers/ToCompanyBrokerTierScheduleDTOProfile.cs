using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Brokers
{
    /// <summary>
    /// CompanyBrokerTierSchedule to CompanyBrokerTierScheduleDTO
    /// </summary>
    public class ToCompanyBrokerTierScheduleDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerTierSchedule, CompanyBrokerTierScheduleDTO>();
        }
    }
}
