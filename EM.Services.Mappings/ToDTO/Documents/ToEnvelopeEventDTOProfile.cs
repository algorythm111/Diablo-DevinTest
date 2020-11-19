using AutoMapper;
using EM.BusinessLogic.Documents.Envelopes;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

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
