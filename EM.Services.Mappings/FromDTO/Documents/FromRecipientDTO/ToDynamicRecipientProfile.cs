using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToDynamicRecipientProfile : AutoMapper.Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, DynamicRecipient>()
                .IncludeBase<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.DynamicType, src => src.ResolveUsing(x => x.DynamicType.EnumParse<RecipientDynamicType>()))
                .IgnoreAllNonExisting();
        }
    }
}
