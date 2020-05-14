using AutoMapper;
using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToDynamicProfile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, Dynamic>()
                .IncludeBase<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.DynamicType, src => src.ResolveUsing(x => x.DynamicType.GetValueFromDescription<RecipientDynamicType>()))
                .IgnoreAllNonExisting();
        }
    }
}
