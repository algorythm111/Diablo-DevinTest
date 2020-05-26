using AutoMapper;
using EM.BusinessLogic.Documents.Links;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromLinkDTO
{
    class ToEquityHolderLinkProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<LinkDTO, EquityHolderLink>()
                .ForMember(dest => dest.EquityHolderId, opt => opt.MapFrom(src => src.EntityId))
                .IgnoreAllNonExisting();
        }
    }
}
