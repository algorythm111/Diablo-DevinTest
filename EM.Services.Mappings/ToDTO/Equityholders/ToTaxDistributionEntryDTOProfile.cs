using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    class ToTaxDistributionEntryDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxDistributionEntry, TaxDistributionEntryDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
