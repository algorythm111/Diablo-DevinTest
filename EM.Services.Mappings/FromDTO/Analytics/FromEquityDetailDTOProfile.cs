using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOutDetailDTO"/> to <see cref="ManagementCarveOutDetail"/>
    /// </summary>
    public class FromEquityDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOutDetailDTO, ManagementCarveOutDetail>();
        }
    }
}