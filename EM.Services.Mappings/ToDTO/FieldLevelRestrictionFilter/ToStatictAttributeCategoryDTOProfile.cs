using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Lookup;
using EM.DTO.FieldLelvelRestriction;
using EM.DTO.Lookup;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.FieldLevelRestrictionFilter
{
    public class ToStatictAttributeCategoryDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StatictAttributeCategory, StatictAttributeCategoryDTO>();
        }
    }
}
