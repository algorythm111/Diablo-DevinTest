using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{    /// <summary>
    /// ESPPPlanFMVDay to string
    /// </summary>
    public class ToESPPDispositionTypeEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPDispositionType, string>().ConvertUsing(src => src.GetDescription());
        }
    }
}