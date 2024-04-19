using AutoMapper;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO.ParticipantAttribute;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.ParticipantAttribute
{
    public class FromParticipantAttributeAutoCompleteDto : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParticipantAttributeAutocompleteDto, ParticipantAttributeAutoCompleteResult>();
        }
        }
}
