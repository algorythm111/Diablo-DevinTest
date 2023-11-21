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
            Mapper.CreateMap<CurrencyInput, CurrencyInputDTO>().ConvertUsing(
                arg => string.IsNullOrEmpty(arg.Currency) ? null : new CurrencyInputDTO() {
                    Value = arg.Value,
                    Currency = arg.Currency
                });
                // arg => arg.Value.HasValue ? new CurrencyInputDTO()
                // {
                //     Value = arg.Value.Value,
                //     Currency = arg.Currency,
                // } : null);

        }
    }
}