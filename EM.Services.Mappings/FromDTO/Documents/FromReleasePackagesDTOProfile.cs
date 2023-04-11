using AutoMapper;
using EM.BusinessLogic.Documents.DocPackages;
using EM.DTO.Documents;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Documents
{
    /// <summary>
    /// <see cref="ReleasePackagesDTO"/> to <see cref="ReleasePackages"/>
    /// </summary>
    public class FromReleasePackagesDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ReleasePackagesDTO, ReleasePackages>();
        }
    }
}
