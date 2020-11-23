using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents.FromRecipientDTO
{
    class Profile : AutoMapper.Profile
    {
        [Trace]
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<RecipientDTO, IRecipient>().ConvertUsing<RecipientTypeConverter>();
        }
    }
}
