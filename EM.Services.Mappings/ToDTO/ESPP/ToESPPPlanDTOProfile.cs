using AutoMapper;
using EM.BusinessLogic.ESPP;
using EM.DTO.ESPP;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.ESPP
{
    /// <summary>
    /// ESPPPlan to ESPPPlanDTO
    /// </summary>
    public class ToESPPPlanDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ESPPPlan, ESPPPlanDTO>()
                .IgnoreAllNonExisting();
        }
    }
}