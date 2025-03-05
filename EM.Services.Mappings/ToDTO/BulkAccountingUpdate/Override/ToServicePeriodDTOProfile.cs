using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.Entities.Helpers;
using System;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// Define automapper profile for ServicePeriod to ServicePeriodDTO
    /// </summary>
    public class ToServicePeriodDTOProfile : Profile
    {
        private static readonly AwardEnumTranslator _awardEnumTranslator = new AwardEnumTranslator();

        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ServicePeriod, ServicePeriodDTO>()
                .ForMember(dest => dest.UnamortizedExpense, opt =>
                {
                    opt.PreCondition(c => !string.IsNullOrWhiteSpace(c.UnamortizedExpense));
                    opt.MapFrom(src => src.UnamortizedExpense.ToUpper().Equals("Y"));
                })
                .ForMember(dest => dest.MetricNumber, opt =>
                {
                    opt.PreCondition(c => IsBasePerformanceGrant(c.GrantTypeCode));
                });
        }

        [Trace]
        private bool IsBasePerformanceGrant(string grantTypeCode)
        {
            return _awardEnumTranslator.TranslateAwardType(grantTypeCode).IsBasePerformanceGrant();
        }
    }
}
