using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// <see cref="CurrencyInput"/> to <see cref="CurrencyInputDTO"/>
    /// </summary>
    public class ToCurrencyInputDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CurrencyInput, CurrencyInputDTO>();
        }
    }
}