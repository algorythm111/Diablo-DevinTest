using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents
{
    public class FromEnvelopeEventDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<EnvelopeEventDTO, EnvelopeEvent>()
                .ForMember(dest => dest.EventType, src => src.ResolveUsing(x => x.EventType.EnumParse<EnvelopeEventType>()))
                .ForMember(dest => dest.MessageType, src => src.ResolveUsing(x => x.EventType?.EnumParse<EnvelopeMessageType>()))
                .IgnoreAllNonExisting();
        }
    }
}
