using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.DTO.Awards;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// StockOptionDTO to StockOption
    /// </summary>
    public class FromStockOptionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<StockOptionDTO, StockOption>()
                .ForMember(dest => dest.ExpenseStartType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseStartType(x.ExpenseStartType)))                
                .IncludeBase<BaseAwardDTO, BaseAward>()
                .IgnoreAllNonExisting();
        }

        
    }


}