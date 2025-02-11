using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// Define automapper profile for ServicePeriod to ServicePeriodDTO
    /// </summary>
    public class ToCancellationExpenseTreatmentDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<CancellationExpenseTreatment, CancellationExpenseTreatmentDTO>();
            //.ForMember(dest => dest.CancellationId, opt => opt.MapFrom(src => src.CancellationId))
            //.ForMember(dest => dest.ClientSequenceNumber, opt => opt.MapFrom(src => src.ClientSequenceNumber))
            //.ForMember(dest => dest.CancellationDate, opt => opt.MapFrom(src => src.CancellationDate))
            //.ForMember(dest => dest.SharesCancelled, opt => opt.MapFrom(src => src.SharesCancelled ?? 0)) // Handle nullable SharesCancelled
            //.ForMember(dest => dest.CancellationReason, opt => opt.MapFrom(src => src.CancellationReason))
            //.ForMember(dest => dest.ExpenseTreatment, opt => opt.MapFrom(src => src.ExpenseTreatment))
            //.ForMember(dest => dest.EffectiveDate, opt => opt.MapFrom(src => src.EffectiveDate))
            //.ForMember(dest => dest.SystemEntryDate, opt => opt.MapFrom(src => src.SystemEntryDate))
            //.ForMember(dest => dest.TransanctionNumber, opt => opt.MapFrom(src => src.TransanctionNumber ?? 0)) // Handle nullable TransanctionNumber
            //.ForMember(dest => dest.VestDateForCancelledShares, opt => opt.MapFrom(src => src.VestDateForCancelledShares))
            //.ForMember(dest => dest.VestDateAsOfDateForCancelledShares, opt => opt.MapFrom(src => src.VestDateAsOfDateForCancelledShares))
            //.ForMember(dest => dest.DEUsCancelled, opt => opt.MapFrom(src => src.DEUsCancelled));

        }
    }
}
