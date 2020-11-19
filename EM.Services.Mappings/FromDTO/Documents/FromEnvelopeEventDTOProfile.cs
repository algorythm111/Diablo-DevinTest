using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Envelopes;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents
{
    public class FromEnvelopeEventDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<EnvelopeEventDTO, EnvelopeEvent>()
                .ForMember(dest => dest.EventType, src => src.ResolveUsing(x => x.EventType.EnumParse<EnvelopeEventType>()))
                .ForMember(dest => dest.MessageType, src => src.ResolveUsing(x => x.EventType?.EnumParse<EnvelopeMessageType>()))
                .IgnoreAllNonExisting();
        }
    }
}
