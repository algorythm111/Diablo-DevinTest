using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using EM.Services.Mappings.FromDTO.Transactions;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Taxes
{
    /// <summary>
    /// ExerciseTaxItemDTO to ExerciseTaxItem
    /// </summary>
    public class FromExerciseTaxItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExerciseTaxItemDTO, ExerciseTaxItem>()
                .ForMember(dest => dest.ApplyTo,
                    src => src.ResolveUsing(x => ReverseTaxEnumMapping.MapTaxAddressApplication(x.ApplyTo)))
                    .ForMember(dest => dest.TransactionType, src => src.ResolveUsing(x => ReverseTransactionEnumMapping.MapTransactionType(x.TransactionType)))
                .IgnoreAllNonExisting();
        }
    }
}