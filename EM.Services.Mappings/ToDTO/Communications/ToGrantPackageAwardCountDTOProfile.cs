using AutoMapper;
using EM.BusinessLogic.Communications;
using EM.DTO.Communications;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Communications
{
    /// <summary>
    /// GrantPackageAwardCount to GrantPackageAwardCountDTO
    /// </summary>
    public class ToGrantPackageAwardCountDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageAwardCount, GrantPackageAwardCountDTO>();
        }
    }
}