using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    class Profile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<RecipientDTO, IRecipient>().ConvertUsing<RecipientTypeConverter>();
        }
    }
}
