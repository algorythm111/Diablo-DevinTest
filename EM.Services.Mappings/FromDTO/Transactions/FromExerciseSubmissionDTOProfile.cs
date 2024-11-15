using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Taxes;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// ExerciseSubmissionDTO to ExerciseSubmission
    /// </summary>
    public class FromExerciseSubmissionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExerciseSubmissionDTO, ExerciseSubmission>()
                .ForMember(dest => dest.ExerciseStatus, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapExerciseStatus(x.ExerciseStatus)))
                .ForMember(dest => dest.AwardPaymentMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardPaymentMethod(x.AwardPaymentMethod)))
                .ForMember(dest => dest.TaxPaymentMethod, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethod(x.TaxPaymentMethod)))
                .ForMember(dest => dest.ShareElectionMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapShareElectionMethod(x.ShareElectionMethod)))
                .ForMember(dest => dest.OrderActionType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapOrderActionType(x.OrderActionType)))
                .ForMember(dest => dest.StockSwapMethod, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapStockSwapMethod(x.StockSwapMethod)))
                .IgnoreAllNonExisting();
        }
    }
}