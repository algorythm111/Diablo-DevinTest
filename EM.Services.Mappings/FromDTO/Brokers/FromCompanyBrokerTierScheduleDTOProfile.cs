using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Brokers
{
    /// <summary>
    /// FromCompanyBrokerTierScheduleDTOProfile
    /// </summary>
    public class FromCompanyBrokerTierScheduleDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<CompanyBrokerTierScheduleDTO, CompanyBrokerTierSchedule>();
        }
    }
}
