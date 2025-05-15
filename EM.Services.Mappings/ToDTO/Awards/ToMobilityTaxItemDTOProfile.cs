using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards
{
    public class ToMobilityTaxItemDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<MobilityTaxItem, MobilityTaxItemDTO>()
                .IgnoreAllNonExisting();
        }
    }
}