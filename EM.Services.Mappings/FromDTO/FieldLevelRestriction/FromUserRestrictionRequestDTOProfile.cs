using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.BusinessLogic.ReportRestriction;
using EM.DTO.FieldLevelRestriction;
using EM.DTO.ReportRestriction;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.FieldLevelRestriction
{
    public class FromUserRestrictionRequestDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserRestrictionRequestDTO, UserRestrictionsToSave>();
            Mapper.CreateMap<RestrictionRequestDTO, RestrictionToSave>();
        }
    }
}
