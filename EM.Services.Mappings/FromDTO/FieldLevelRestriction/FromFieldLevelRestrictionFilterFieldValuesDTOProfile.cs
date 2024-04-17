using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.DTO.FieldLevelRestriction;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.FieldLevelRestriction
{
    internal class FromFieldLevelRestrictionFilterFieldValuesDTOProfile:Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FieldLevelRestrictionFilterFieldValuesDTO, FieldLevelRestrictionFilterFieldValues>();
        }
    }
}
