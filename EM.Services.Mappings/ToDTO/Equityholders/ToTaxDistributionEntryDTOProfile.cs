using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Equityholders
{
    class ToTaxDistributionEntryDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<TaxDistributionEntry, TaxDistributionEntryDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
