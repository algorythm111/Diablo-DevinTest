using EM.BusinessLogic.Documents.Packages;
using EM.DTO.Documents;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class Profile : AutoMapper.Profile
    {
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<PackageDTO, IPackage>().ConvertUsing<PackageTypeConverter>();
        }
    }
}
