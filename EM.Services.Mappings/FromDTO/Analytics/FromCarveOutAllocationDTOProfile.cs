using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.DTO.Analytics;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="CarveOutAllocationDTO"/> to <see cref="CarveOutAllocation"/> 
    /// </summary>
    class FromCarveOutAllocationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CarveOutAllocationDTO, CarveOutAllocation>();
        }
    }
}
