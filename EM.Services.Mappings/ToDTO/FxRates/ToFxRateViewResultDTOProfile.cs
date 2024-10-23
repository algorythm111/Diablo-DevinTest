using AutoMapper;
using EM.BusinessLogic.FxRates;
using EM.DTO.FxRates;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.FxRates
{
    /// <summary>
    /// This will map the view result response to DTO.
    /// </summary>
    public class ToFxRateViewResultDTOProfile : Profile
    {
        /// <summary>
        /// 
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FxRateViewResult, FxRateViewResultDTO>().IgnoreAllNonExisting();
        }
    }
}
