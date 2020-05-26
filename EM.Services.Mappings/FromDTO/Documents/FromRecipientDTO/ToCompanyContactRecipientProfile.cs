using AutoMapper;
using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    public class ToCompanyContactRecipientProfile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<RecipientDTO, CompanyContactRecipient>()
                .IncludeBase<RecipientDTO, RecipientBase>()
                .ForMember(dest => dest.CompanyContactId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
