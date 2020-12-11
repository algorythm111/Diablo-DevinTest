using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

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
