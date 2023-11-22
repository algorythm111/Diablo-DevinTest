using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// <see cref="InUseCurrencySymbol"/> to <see cref="InUseCurrencySymbolDTO"/>
    /// </summary>
    public class ToCurrencySymbolInUseDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InUseCurrencySymbol, InUseCurrencySymbolDTO>().IgnoreAllNonExisting();
        }
    }
}
