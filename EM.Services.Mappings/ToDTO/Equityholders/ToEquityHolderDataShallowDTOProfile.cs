using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    /// <summary>
    /// EquityHolderDataShallow to EquityHolderDataShallowDTO
    /// </summary>
    public class ToEquityHolderDataShallowDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderDataShallow, EquityHolderDataShallowDTO>();
        }
    }
}