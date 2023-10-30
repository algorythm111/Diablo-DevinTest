using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// <see cref="CurrencyInputDTO"/> to <see cref="CurrencyInput"/>
    /// </summary>
    public class FromCurrencyInputDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CurrencyInputDTO, CurrencyInput>();
        }
    }
}