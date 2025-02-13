using AutoMapper;
using Datadog.Trace.Annotations;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.BusinessLogic.BulkAccountingUpdate.Override.CancellationExpenseTreatment;
using EM.Entities.Helpers;
using EM.BusinessLogic.Awards.Enums;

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
            Mapper.CreateMap<CancellationExpenseTreatment, CancellationExpenseTreatmentDTO>()
                .ForMember(dest => dest.CancellationReason, opt =>
                {
                    opt.PreCondition(c => HasValidCancellationData(c));
                    opt.MapFrom(src => GetTranslatedCancellationReason(src));
                })
                .ForMember(dest => dest.ExpenseTreatment, opt =>
                {
                    opt.PreCondition(c => HasValidCancellationData(c));
                    opt.MapFrom(src => GetTranslatedExpenseTreatment(src));
                });
        }

        [Trace]
        private bool HasValidCancellationData(CancellationExpenseTreatment x)
        {
            return !string.IsNullOrWhiteSpace(x.TransactionCode) || !string.IsNullOrWhiteSpace(x.CancellationReason);
        }

        [Trace]
        private CancellationReason? GetTranslatedCancellationReason(CancellationExpenseTreatment src)
        {
            var reasonToUse = !string.IsNullOrWhiteSpace(src.TransactionCode) ? src.TransactionCode : src.CancellationReason;
            return new AwardEnumTranslator().TranslateCancellationReason(reasonToUse);
        }

        [Trace]
        private ExpenseTreatment? GetTranslatedExpenseTreatment(CancellationExpenseTreatment src)
        {
            var reasonToUse = !string.IsNullOrWhiteSpace(src.TransactionCode) ? src.TransactionCode : src.CancellationReason.ToString();
            return new AwardEnumTranslator().TranslateExpenseTreatment(reasonToUse);
          
        }


    }
}