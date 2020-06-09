using AutoMapper;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToDistributionGroupRecipientProfile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, DistributionGroupRecipient>()
                .IncludeBase<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.DistributionGroupId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
