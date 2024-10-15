using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    public class Profile : AutoMapper.Profile
    {
        [Trace]
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<LinkDTO, ILink>().ConvertUsing<LinkTypeConverter>();
        }
    }
}
