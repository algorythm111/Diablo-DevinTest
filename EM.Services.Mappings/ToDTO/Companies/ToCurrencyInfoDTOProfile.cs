using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Companies
{
    /// <summary>
    /// <see cref="CurrencyInfo"/> to <see cref="CurrencyInfoDTO"/>
    /// </summary>
    public class ToCurrencyInfoDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CurrencyInfo, CurrencyInfoDTO>().IgnoreAllNonExisting();
        }
    }
}