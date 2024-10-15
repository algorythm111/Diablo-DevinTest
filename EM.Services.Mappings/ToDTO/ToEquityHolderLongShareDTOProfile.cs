using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO
{
    /// <summary>
    /// EquityHolderLongShare to EquityHolderLongShareDTO
    /// </summary>
    public class ToEquityHolderLongShareDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LongShare, LongShareDTO>();
        }
    }
}
