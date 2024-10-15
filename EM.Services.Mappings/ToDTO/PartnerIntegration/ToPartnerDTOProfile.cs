using AutoMapper;
using EM.BusinessLogic.PartnerIntegration;
using EM.DTO.PartnerIntegration;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.PartnerIntegration
{
    /// <summary>
    /// From Partner to PartnerDTO
    /// </summary>
    public class ToPartnerDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Partner, PartnerDTO>().IgnoreAllNonExisting();
        }
    }
}
