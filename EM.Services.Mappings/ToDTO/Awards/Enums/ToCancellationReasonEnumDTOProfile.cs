using AutoMapper;
using EM.BusinessLogic.Awards.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Awards.Enums
{
    /// <summary>
    /// CancellationReason to string
    /// </summary>
    public class ToCancellationReasonEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<CancellationReason, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}