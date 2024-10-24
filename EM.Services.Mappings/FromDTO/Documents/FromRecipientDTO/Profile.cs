using EM.BusinessLogic.Documents.Recipients;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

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
