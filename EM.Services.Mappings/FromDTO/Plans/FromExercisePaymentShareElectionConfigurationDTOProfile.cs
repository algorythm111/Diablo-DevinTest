using AutoMapper;
using EM.BusinessLogic.Plans;
using EM.DTO.Plans;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Taxes;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Plans
{
    /// <summary>
    /// ExercisePaymentShareElectionConfigurationDTO to ExercisePaymentShareElectionConfiguration
    /// </summary>
    public class FromExercisePaymentShareElectionConfigurationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExercisePaymentShareElectionConfigurationDTO, ExercisePaymentShareElectionConfiguration>()
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.AllowedGrantPaymentMethods, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardPaymentMethodCollection(x.AllowedGrantPaymentMethods)))
                .ForMember(dest => dest.AllowedShareElectionMethods, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapShareElectionMethodCollection(x.AllowedShareElectionMethods)))
                .ForMember(dest => dest.AllowedTaxPaymentMethods, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethodCollection(x.AllowedTaxPaymentMethods)));
        }
    }
}