using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    class FromTaxDistributionEntryDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxDistributionEntryDTO, TaxDistributionEntry>()
                .IgnoreAllNonExisting();
        }
    }
}
