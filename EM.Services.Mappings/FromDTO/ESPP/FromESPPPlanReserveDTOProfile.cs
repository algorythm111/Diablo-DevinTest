using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;

namespace EM.Services.Mappings.FromDTO.ESPP
{
    /// <summary>
    /// ESPPPlanReserveDTO to ESPPPlanReserve
    /// </summary>
    public class FromESPPPlanReserveDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlanReserveDTO, ESPPPlanReserve>();
        }

    }
}