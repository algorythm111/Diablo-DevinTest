using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;

/// <summary>
/// Cap Control Break point analysis Value DTO Profile
/// </summary>
namespace EM.Services.Mappings.ToDTO.CapControls
{
    class ToBreakPointDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<BreakpointReport, BreakpointReportDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
