using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Brokers
{
    /// <summary>
    /// FromCompanyBrokerTierScheduleDTOProfile
    /// </summary>
    public class FromCompanyBrokerTierScheduleDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerTierScheduleDTO, CompanyBrokerTierSchedule>();
        }
    }
}
