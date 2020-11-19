using AutoMapper;
using EM.BusinessLogic.Brokers;
using EM.DTO.Brokers;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Brokers
{
    /// <summary>
    /// Broker Schedule DTO Profile
    /// </summary>
    public class FromScheduleDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ScheduleDTO, Schedule>()
                .IgnoreAllNonExisting();
        }
    }
}