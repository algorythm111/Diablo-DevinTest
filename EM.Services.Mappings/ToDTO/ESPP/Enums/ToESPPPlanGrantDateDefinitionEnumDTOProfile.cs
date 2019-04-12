using AutoMapper;
using EM.BusinessLogic.ESPP.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.ESPP.Enums
{
    /// <summary>
    /// ESPPPlanGrantDateDefinition to string
    /// </summary>

    public class ToESPPPlanGrantDateDefinitionEnumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanGrantDateDefinition, string>().ConvertUsing(src => src.GetDescription());
        }


    }
}