using AutoMapper;
using EM.BusinessLogic.Documents.Envelopes;
using EM.DTO.Documents;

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
        protected override void Configure()
        {
            Mapper.CreateMap<EnvelopeEvent, EnvelopeEventDTO>();
        }
    }
}
