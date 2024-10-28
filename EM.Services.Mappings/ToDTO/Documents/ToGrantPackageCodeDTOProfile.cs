using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// <see cref="GrantPackageCode"/> to <see cref="GrantPackageCodeDTO"/>
    /// </summary>
    public class ToGrantPackageCodeDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantPackageCode, GrantPackageCodeDTO>();
        }
    }
}
