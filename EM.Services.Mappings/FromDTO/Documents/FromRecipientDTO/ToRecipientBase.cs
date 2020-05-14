using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToRecipientBase : AutoMapper.Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.Authentication, src => src.ResolveUsing(x => x.Authentication.GetValueFromDescription<RecipientAuth>()))
                .ForMember(dest => dest.Role, src => src.ResolveUsing(x => x.Role.GetValueFromDescription<RecipientRole>()))
                .IgnoreAllNonExisting();
        }
    }
}
