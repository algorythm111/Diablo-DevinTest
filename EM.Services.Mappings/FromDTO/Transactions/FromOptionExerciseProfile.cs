using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using EM.Services.Mappings.FromDTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Services.Mappings.FromDTO.Taxes;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// OptionExerciseDTO to OptionExercise
    /// </summary>
    public class FromOptionExerciseProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<OptionExerciseDTO, OptionExercise>()
                .ForMember(dest => dest.TransactionType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTransactionType(x.TransactionType)))
                .ForMember(dest => dest.ExerciseStatus, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapExerciseStatus(x.ExerciseStatus)))
                .ForMember(dest => dest.PaymentMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardPaymentMethod(x.PaymentMethod)))
                .ForMember(dest => dest.TaxPayment, src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxPaymentMethod(x.TaxPayment)))
                .ForMember(dest => dest.ShareElection, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapShareElectionMethod(x.ShareElection)))
                .ForMember(dest => dest.SarRoundingRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.SarRoundingRule)))
                .ForMember(dest => dest.GrantPriceRoundingRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.GrantPriceRoundingRule)))
                .ForMember(dest => dest.TaxPaymentRoundingRule, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingRule(x.TaxPaymentRoundingRule)))
                .ForMember(dest => dest.UpResidualTreatment, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingResidualTreatment(x.UpResidualTreatment)))
                .ForMember(dest => dest.DownResidualTreatment, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapRoundingResidualTreatment(x.DownResidualTreatment)))
                .ForMember(dest => dest.CommissionBasis, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapCommissionBasis(x.CommissionBasis)))
                .ForMember(dest => dest.StockSwapMethod, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapStockSwapMethod(x.StockSwapMethod)))
                .ForMember(dest => dest.CancellationReason, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapCancellationReason(x.CancellationReason)))
                .Ignore(dest => dest.StockOption)
                .Ignore(dest => dest.EquityHolder)
                .IgnoreAllNonExisting();
        }
    }
}