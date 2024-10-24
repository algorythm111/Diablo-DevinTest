using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Analytics
{
    /// <summary>
    /// <see cref="CarveOutAllocation"/> to <see cref="CarveOutAllocationDTO"/> 
    /// </summary>
    public class ToCarveOutAllocationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CarveOutAllocation, CarveOutAllocationDTO>();
        }
    }
}
