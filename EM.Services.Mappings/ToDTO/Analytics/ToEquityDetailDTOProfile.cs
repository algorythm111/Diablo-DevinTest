using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOutDetail"/> to <see cref="ManagementCarveOutDetailDTO"/>
    /// </summary>
    public class ToEquityDetailDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOutDetail, ManagementCarveOutDetailDTO>();
        }
    }
}