using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// StockOptionCancellationDTO to StockOptionCancellation
    /// </summary>
    public class FromStockOptionCancellationDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockOptionCancellationDTO, StockOptionCancellation>()
                .ForMember(dest => dest.CancellationReason,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapCancellationReason(x.CancellationReason)))
                    .IgnoreAllNonExisting()

                 .ForMember(dest => dest.ExpenseTreatment,
                    src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapExpenseTreatment(x.ExpenseTreatment)))
                    .IgnoreAllNonExisting();
        }
    }
}