using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class Profile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<PackageDetailDTO, IPackage>().ConvertUsing<PackageTypeConverter>();
        }
    }
}
