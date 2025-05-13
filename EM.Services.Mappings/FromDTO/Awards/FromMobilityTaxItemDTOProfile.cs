using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Awards
{
    public class FromMobilityTaxItemDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<MobilityTaxItemDTO, MobilityTaxItem>().IgnoreAllNonExisting();
        }
    }
}