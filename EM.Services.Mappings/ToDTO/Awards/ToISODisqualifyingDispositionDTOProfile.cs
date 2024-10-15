using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Awards;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ISODisqualifyingDisposition to ISODisqualifyingDispositionDTO
    /// </summary>
    public class ToISODisqualifyingDispositionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ISODisqualifyingDisposition, ISODisqualifyingDispositionDTO>();
        }
    }
}