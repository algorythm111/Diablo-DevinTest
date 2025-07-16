using AutoMapper;
using EM.BusinessLogic.Taxes;
using EM.DTO.Taxes;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Taxes
{
    /// <summary>
    /// ExerciseTaxItem to ExerciseTaxItemDTO
    /// </summary>
    public class ToExerciseTaxItemDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ExerciseTaxItem, ExerciseTaxItemDTO>()
                .ForMember(dest => dest.ApplyTo, opt => opt.ResolveUsing(src =>
                (!string.IsNullOrEmpty(src.TaxGroupName) && src.ApplyTo == BusinessLogic.Taxes.Enums.TaxAddressApplication.TaxGroup)
                ? string.Concat(src.ApplyTo.ToString(), " - ", src.TaxGroupName)
                : src.ApplyTo.ToString()
                ));
        }
    }
}