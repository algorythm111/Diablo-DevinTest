using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    /// <summary>
    /// CapTableInfo Value DTO Profile
    /// </summary>
    public class ToPreferredNonConvertibleSeriesDTOProfile : Profile
    {
        /// <inheritdoc />
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PreferredNonConvertibleSeriesData, PreferredNonConvertibleSeriesDataDTO>()
                .IgnoreAllNonExisting();
        }
    }
}