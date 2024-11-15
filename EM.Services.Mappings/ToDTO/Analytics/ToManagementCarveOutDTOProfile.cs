using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOut"/> to <see cref="ManagementCarveOutDTO"/>
    /// </summary>
    public class ToManagementCarveOutDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOut, ManagementCarveOutDTO>();
        }
    }
}