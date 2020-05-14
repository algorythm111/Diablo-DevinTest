using AutoMapper;
using EM.BusinessLogic.Documents.Packages;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class ToSeedCapitalAcceptanceProfile : Profile
    {        
        protected override void Configure()
        {
            Mapper.CreateMap<PackageDTO, SeedCapitalAcceptance>().IgnoreAllNonExisting();
        }
    }
}
