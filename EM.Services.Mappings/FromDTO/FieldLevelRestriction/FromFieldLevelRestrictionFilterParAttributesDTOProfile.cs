using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.DTO.FieldLevelRestriction;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.FieldLevelRestriction
{
    public class FromFieldLevelRestrictionFilterParAttributesDTOProfile:Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FieldLevelRestrictionFilterParAttributesDTO, FieldLevelRestrictionFilterParticipantAttributes>();
        }
    }
}
