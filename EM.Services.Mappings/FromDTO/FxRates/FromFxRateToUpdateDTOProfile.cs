using AutoMapper;
using EM.BusinessLogic.FxRates;
using EM.DTO.FxRates;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.FxRates
{
    /// <summary>
    /// This will map fx rate update dto to fx rate business object.
    /// </summary>
    public class FromFxRateToUpdateDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FxRateToUpdateDTO, FxRateToUpdate>();
        }
    }
}
