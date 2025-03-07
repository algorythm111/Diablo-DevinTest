using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.Entities.Helpers;
using EM.BusinessLogic.Awards.Helpers;
using System.Data.SqlClient;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ForfeitureRateOverride to forfeitureRateOverrideDTO
    /// </summary>
    public class ToForfeitureRateDTOProfile : Profile
    {
        private readonly AwardEnumTranslator _awardEnumTranslator = new AwardEnumTranslator();
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverride, ForfeitureRateOverrideDTO>()
               .ForMember(dest => dest.MetricNumber, opt =>
               {
                   opt.PreCondition(f => isPerformanceAwardType(f));
                   opt.MapFrom(src => src.MetricNumber);
               });
        }

        [Trace]
        public bool isPerformanceAwardType(ForfeitureRateOverride forfeitureRateOverride)
        {
            if (string.IsNullOrWhiteSpace(forfeitureRateOverride.AwardType))
            {
                return false;
            }

            AwardType awardType = _awardEnumTranslator.TranslateAwardType(forfeitureRateOverride.AwardType);
            return AwardEnumHelper.IsPerformance(awardType);

        }
    }
}