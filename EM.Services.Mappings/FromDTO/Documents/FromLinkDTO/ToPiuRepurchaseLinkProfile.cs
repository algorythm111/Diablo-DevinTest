using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToPiuRepurchaseLinkProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, PIURepurchaseLink>()
                .ForMember(dest => dest.StockRepurchaseId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
