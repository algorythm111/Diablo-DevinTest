using AutoMapper;
using EM.BusinessLogic.Equityholders;
using EM.DTO.Equityholders;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Equityholders
{
    class FromTaxDistributionEntryDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<TaxDistributionEntryDTO, TaxDistributionEntry>()
                .IgnoreAllNonExisting();
        }
    }
}
