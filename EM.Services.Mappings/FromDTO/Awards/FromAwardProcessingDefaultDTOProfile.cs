using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// AwardProcessingDefaultDTO to AwardProcessingDefault
    /// </summary>
    public class FromAwardProcessingDefaultDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardProcessingDefaultDTO, AwardProcessingDefault>()
                .ForMember(dest => dest.TaxEvent,
                    src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTransactionType(x.TaxEvent)))
                .ForMember(dest => dest.TaxPaymentMethod,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardPaymentMethod(x.TaxPaymentMethod)))
                .ForMember(dest => dest.ShareElection,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapShareElectionMethod(x.ShareElection)))
                .ForMember(dest => dest.ElectionMethod,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapElectionMethod(x.ElectionMethod)));
        }
    }
}