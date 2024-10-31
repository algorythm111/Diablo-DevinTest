using AutoMapper;
using EM.BusinessLogic.Documents;
using EM.DTO.Documents;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Documents
{
    /// <summary>
    /// <see cref="SecuritySlice"/> to <see cref="SecuritySliceDTO"/>
    /// </summary>
    public class ToSecuritySliceDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SecuritySlice, SecuritySliceDTO>();
        }
    }
}
