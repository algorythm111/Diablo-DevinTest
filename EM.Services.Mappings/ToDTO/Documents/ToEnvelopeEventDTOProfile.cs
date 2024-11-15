using AutoMapper;
using EM.BusinessLogic.Documents.Envelopes;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// EnvelopeEvent to EnvelopeEventDTO
    /// </summary>
    public class ToEnvelopeEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EnvelopeEvent, EnvelopeEventDTO>();
        }
    }
}
