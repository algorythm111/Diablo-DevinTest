using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// EquityHolderRSGrant to EquityHolderRSGrantDTO
    /// </summary>
    public class ToEquityHolderRSGrantDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EquityHolderRSGrant, EquityHolderRSGrantDTO>();
        }
    }
}
