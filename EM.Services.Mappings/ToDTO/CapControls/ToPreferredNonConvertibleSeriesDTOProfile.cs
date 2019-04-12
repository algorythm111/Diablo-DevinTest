using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.BusinessLogic.InboundLogistics;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.CapControls
{
    /// <summary>
    /// CapTableInfo Value DTO Profile
    /// </summary>
    public class ToPreferredNonConvertibleSeriesDTOProfile : Profile
    {
        /// <inheritdoc />
        protected override void Configure()
        {
            Mapper.CreateMap<PreferredNonConvertibleSeriesData, PreferredNonConvertibleSeriesDataDTO>()
                .IgnoreAllNonExisting();
        }
    }
}