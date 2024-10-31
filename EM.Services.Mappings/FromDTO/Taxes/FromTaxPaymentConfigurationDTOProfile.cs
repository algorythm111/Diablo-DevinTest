using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// TaxPaymentConfigurationDTO to TaxPaymentConfiguration
    /// </summary>
    public class FromTaxPaymentConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<TaxPaymentConfigurationDTO, TaxPaymentConfiguration>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.DefaultTaxPaymentMethod, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethod(x.DefaultTaxPaymentMethod)))
                .ForMember(dest => dest.DefaultTaxPaymentMethodDuringBlackout, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethod(x.DefaultTaxPaymentMethodDuringBlackout)))
                .ForMember(dest => dest.TaxPaymentElectionChoices, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethodCollection(x.TaxPaymentElectionChoices)))
                .ForMember(dest => dest.PiuVestingType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapPiuVestingMethod(x.PiuVestingType)))
                .IgnoreAllNonExisting();
        }
    }
}