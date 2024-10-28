using AutoMapper;
using EM.BusinessLogic.FieldLevelRestriction;
using EM.DTO.FieldLelvelRestriction;
using EM.DTO.FieldLevelRestriction;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.FieldLevelRestriction;

namespace EM.Services.Mappings.ToDTO.FieldLevelRestrictionFilter
{
    public class ToFieldLevelRestrictionFilterDTOProfile:Profile
    {
        [Trace]
        protected override void Configure()
        {
            
            Mapper.CreateMap<EM.BusinessLogic.FieldLevelRestriction.FieldLevelRestrictionFilter, FieldLevelRestrictionFilterDTO>();
        }
    }
}
