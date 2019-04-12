using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPlanReserve to ESPPPlanReserveDTO
    /// </summary>
    public class ToESPPPlanFMVDefinitionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanFMVDefinition, ESPPPlanFMVDefinitionDTO>();
        }
    }
}