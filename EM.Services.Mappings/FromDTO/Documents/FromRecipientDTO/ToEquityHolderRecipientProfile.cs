using AutoMapper;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToEquityHolderRecipientProfile : AutoMapper.Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, EquityHolderRecipient>()
                .IncludeBase<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.EquityHolderId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
