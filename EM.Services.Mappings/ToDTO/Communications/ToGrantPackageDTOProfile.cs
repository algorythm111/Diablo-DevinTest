using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackage to GrantPackageDTO
    /// </summary>
    public class ToGrantPackageDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackage, GrantPackageDTO>();
        }
    }
}