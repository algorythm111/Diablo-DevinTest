using AutoMapper;
using EM.BusinessLogic.Termination;
using EM.DTO.Termination;

namespace EM.Services.Mappings.ToDTO.Termination
{
    public class ToProrationSettingsDTOProfile : Profile
    {
        protected override void Configure()
        {
            Mapper.CreateMap<ProrationSettings, ProrationSettingsDTO>()
                .ForMember(dest => dest.Numerator, opt => opt.MapFrom(src => new ProrationNumeratorDTO
                {
                    StartDate = src.NumeratorStartDate,
                    StartDateType = src.NumeratorStartDateType,
                    EndDateType = src.NumeratorEndDateType,
                    Rounding = src.NumeratorRounding
                }))
                .ForMember(dest => dest.Denominator, opt => opt.MapFrom(src => new ProrationDenominatorDTO
                {
                    StartDate = src.DenominatorStartDate,
                    StartDateType = src.DenominatorStartDateType,
                    EndDateType = src.DenominatorEndDateType,
                    EndDate = src.DenominatorEndDate,
                    Rounding = src.DenominatorRounding
                }));
        }
    }
}