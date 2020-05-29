using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    public class Profile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<LinkDTO, ILink>().ConvertUsing<LinkTypeConverter>();
        }
    }
}
