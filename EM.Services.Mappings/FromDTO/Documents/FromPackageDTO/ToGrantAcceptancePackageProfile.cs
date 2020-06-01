using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class ToGrantAcceptancePackageProfile : Profile
    {        
        protected override void Configure()
        {
            Mapper.CreateMap<PackageDetailDTO, GrantAcceptancePackage>().IgnoreAllNonExisting();
        }
    }
}
