using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    public class ToSharesNotSentDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SharesNotSent, SharesNotSentDTO>()
                .IgnoreAllNonExisting();
        }
    }
}