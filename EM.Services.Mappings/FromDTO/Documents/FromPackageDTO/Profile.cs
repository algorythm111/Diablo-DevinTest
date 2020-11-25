using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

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
