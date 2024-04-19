using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ParticipantAttribute
{
    public class ToParticipantAttributeAutoComplete : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.AllowNullDestinationValues = true;
            Mapper.Configuration.AllowNullCollections = true;
            Mapper.CreateMap<ParticipantAttributeAutoCompleteResult, ParticipantAttributeAutocompleteDto>().ForMember(s=>s.AttributeValues,c=>c.MapFrom(m=>m.AttributeValues));
        }
    }
}
