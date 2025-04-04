using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;
using EM.DTO.BulkAccountingUpdate.Override.FairValueOverride;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;
using System;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// Define automapper profile for FairValueOverride to FairValueDTO
    /// </summary>
    public class ToFairValueDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FairValueOverride, FairValueOverrideDTO>()
            .ForMember(dest => dest.AccountingStandard, opt =>
            {
                opt.PreCondition(c => HasValidAccountingStandard(c));
                opt.MapFrom(src => GetTranslatedAccountingStandard(src).GetDescription());
            })
            .ForMember(dest => dest.Metric, opt =>
            {
                opt.PreCondition(f => f.MetricNumber.HasValue && !string.IsNullOrWhiteSpace(f.MetricName));
                opt.MapFrom(src => $"{src.MetricNumber} - {src.MetricName}");
            });
        }

        private AccountingStandard? GetTranslatedAccountingStandard(FairValueOverride x)
        {
            var accountingStandard = BulkAccountingEnumTranslator.TranslateAccountingStandard(x.AccountingStandardCode);
            return accountingStandard;

        }

        private bool HasValidAccountingStandard(FairValueOverride c)
        {
            return !string.IsNullOrWhiteSpace(c.AccountingStandardCode);

        }
    }
}
