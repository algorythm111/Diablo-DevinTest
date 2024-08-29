using AutoMapper;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.GrantAttribute;
using EM.DTO.Awards;
using EM.DTO.GrantAttribute;
using EM.Services.Mappings.FromDTO.Plans;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Awards
{
    /// <summary>
    /// BaseAwardDTO to BaseAward
    /// </summary>
    public class FromBaseAwardDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<BaseAwardDTO, BaseAward>()
                .ForMember(dest => dest.GrantStatus, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapGrantStatus(x.GrantStatus)))
                .ForMember(dest => dest.AwardType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardType(x.AwardType)))
                .ForMember(dest => dest.EmployeeAwardAccountingMethod, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapEmployeeAwardAccountingMethod(x.EmployeeAwardAccountingMethod)))
                .ForMember(dest => dest.GrantActionSetup, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapGrantActionSetup(x.GrantActionSetup)))
                .ForMember(dest => dest.GrantActionStatus, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapGrantActionStatus(x.GrantActionStatus)))
                .ForMember(dest => dest.SpecialInstructions, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapSpecialInstructions(x.SpecialInstructions)))
                .ForMember(dest => dest.ExpenseStartType, src => src.ResolveUsing(x => ReversePlanEnumMapping.MapExpenseStartType(x.ExpenseStartType)))
                .ForMember(dest => dest.AwardSuspensionType, src => src.ResolveUsing(x => ReverseAwardEnumMapping.MapAwardSuspensionType(x.AwardSuspensionType)))
               // .ForMember(dest => dest.GrantAttributes, opt => opt.MapFrom(src => new GrantAttributeMappingDto{}))
                .IgnoreAllNonExisting();

            //Mapper.CreateMap<GrantAttributeMappingResult, GrantAttributeMappingDto>();
                
        }
    }
}