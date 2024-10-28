using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Documents.FromPackageDTO
{
    public class Profile : AutoMapper.Profile
    {
        [Trace]
        protected override void Configure()
        {
            AutoMapper.Mapper.CreateMap<PackageDetailDTO, IPackage>().ConvertUsing<PackageTypeConverter>();
        }
    }
}
