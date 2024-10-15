using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// <see cref="CurrencySettings"/> to <see cref="CurrencySettingsDTO"/>
    /// </summary>
    public class ToCurrencySettingsDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CurrencySettings, CurrencySettingsDTO>().IgnoreAllNonExisting();
        }
    }
}