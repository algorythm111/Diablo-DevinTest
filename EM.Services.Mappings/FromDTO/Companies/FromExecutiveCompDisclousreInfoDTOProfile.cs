using AutoMapper;
using EM.BusinessLogic.Companies;
using EM.DTO.Companies;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Companies
{
    /// <summary>
    /// 
    /// </summary>
    public class FromExecutiveCompDisclousreInfoDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExecutiveCompDisclosureInfoDTO, ExecutiveCompDisclosureInfo>()
                .ForMember(dest => dest.FMVBasis, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapFMVBasis(x.FMVBasis)))
                .ForMember(dest => dest.PriceDay, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapPriceDay(x.PriceDay)))
                .ForMember(dest => dest.ExchangeClosedRule, src => src.ResolveUsing(x => ReverseCompaniesEnumMapping.MapExchangeClosedRule(x.ExchangeClosedRule)))
                .IgnoreAllNonExisting();
        }
    }
}