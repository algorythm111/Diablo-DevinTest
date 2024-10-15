using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// <see cref="CurrencySettingsDTO"/> to <see cref="CurrencySettings"/>
    /// </summary>
    public class FromCurrencySettingsDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CurrencySettingsDTO, CurrencySettings>();
        }
    }
}