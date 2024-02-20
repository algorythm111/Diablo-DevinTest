using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// <see cref="CurrencyInfoDTO"/> to <see cref="CurrencyInfo"/>
    /// </summary>
    public class FromCurrencyInfoDTOProfile : Profile
    {
        /// <inheritdoc/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CurrencyInfoDTO, CurrencyInfo>();
        }
    }
}