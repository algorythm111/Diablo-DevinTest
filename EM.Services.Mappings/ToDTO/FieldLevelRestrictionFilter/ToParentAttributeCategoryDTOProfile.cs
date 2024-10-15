using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.Users;
using EM.DTO.FieldLelvelRestriction;
using EM.DTO.Users;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.FieldLevelRestrictionFilter
{
    public class ToParentAttributeCategoryDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ParentAttributeCategory, ParentAttributeCategoryDTO>();
        }
    }
}
