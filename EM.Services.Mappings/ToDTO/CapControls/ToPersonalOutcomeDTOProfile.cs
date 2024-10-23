using AutoMapper;
using EM.BusinessLogic.CapControls;
using EM.DTO.CapControls;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

/// <summary>
/// Cap Control Personal Outcome Value DTO Profile
/// </summary>
namespace EM.Services.Mappings.ToDTO.CapControls
{
    class ToPersonalOutcomeDTOProfile : Profile
    {
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PersonalOutcome, PersonalOutcomeReportDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.InvestorDTO, PersonalOutcomeReportDTO.InvestorDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.InvestorInformation, PersonalOutcomeReportDTO.InvestorInformation>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.ClosingInformation, PersonalOutcomeReportDTO.ClosingInformation>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.SummaryDTO, PersonalOutcomeReportDTO.SummaryDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.TotalDTO, PersonalOutcomeReportDTO.TotalDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.CarveOutDTO, PersonalOutcomeReportDTO.CarveOutDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.CommonDTO, PersonalOutcomeReportDTO.CommonDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.RestrictDTO, PersonalOutcomeReportDTO.RestrictDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.ExerciseDTO, PersonalOutcomeReportDTO.ExerciseDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.ConvertibleDTO, PersonalOutcomeReportDTO.ConvertibleDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.PreferredDTO, PersonalOutcomeReportDTO.PreferredDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.SAFEDTO, PersonalOutcomeReportDTO.SAFEDTO>()
                .IgnoreAllNonExisting();
            Mapper.CreateMap<PersonalOutcome.SARDTO, PersonalOutcomeReportDTO.SARDTO>()
                .IgnoreAllNonExisting();
        }
    }
}
