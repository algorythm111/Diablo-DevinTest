using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Home;
using EM.DTO.FieldLevelRestriction;
using EM.DTO.Home;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO
{
    internal class FromFieldLevelRestrictionFilterDTOProfile:Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FieldLevelRestrictionFilterDTO, FieldLevelRestrictionFilter>();
        }
    }
}
