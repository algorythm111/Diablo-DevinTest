using AutoMapper;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.DTO.Documents.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToRecipientBase : AutoMapper.Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.Authentication, src => src.ResolveUsing(x => x.Authentication.EnumParse<RecipientAuth>()))
                .ForMember(dest => dest.Role, src => src.ResolveUsing(x => x.Role.EnumParse<RecipientRole>()))
                .IgnoreAllNonExisting();
        }
    }
}
