using AutoMapper;
using EM.BusinessLogic.CapControls.Common;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    public class ToAdjustmentDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<Adjustment, AdjustmentDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
