using AutoMapper;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Termination
{
    public class FromProrationSettingsDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<ProrationSettingsDTO, ProrationSettings>()
                .ForMember(dest => dest.RoundingRule, opt => opt.MapFrom(src => src.RoundingRule.GetValueFromDescription<RoundingRule>()))
                .ForMember(dest => dest.NumeratorStartDate, opt => opt.MapFrom(src => src.Numerator.StartDate))
                .ForMember(dest => dest.NumeratorStartDateType, opt => opt.MapFrom(src => src.Numerator.StartDateType))
                .ForMember(dest => dest.NumeratorEndDateType, opt => opt.MapFrom(src => src.Numerator.EndDateType))
                .ForMember(dest => dest.NumeratorRounding, opt => opt.MapFrom(src => src.Numerator.Rounding))
                .ForMember(dest => dest.DenominatorEndDateType, opt => opt.MapFrom(src => src.Denominator.EndDateType))
                .ForMember(dest => dest.DenominatorEndDate, opt => opt.MapFrom(src => src.Denominator.EndDate))
                .ForMember(dest => dest.DenominatorRounding, opt => opt.MapFrom(src => src.Denominator.Rounding));
        }
    }
}