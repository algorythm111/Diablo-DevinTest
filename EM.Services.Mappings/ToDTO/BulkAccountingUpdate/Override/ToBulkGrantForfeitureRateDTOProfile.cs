using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.Entities.Helpers;
using EM.BusinessLogic.Awards.Helpers;

namespace EM.Services.Mappings.ToDTO.Awards
{
    /// <summary>
    /// ForfeitureRateOverride to forfeitureRateOverrideDTO
    /// </summary>
    public class ToBulkGrantForfeitureRateDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<ForfeitureRateOverride, forfeitureRateOverrideDTO>()
               .ForMember(dest => dest.MetricNumber, opt =>
               {
                   opt.PreCondition(f => isPerformanceAwardType(f));
                   opt.MapFrom(src => src.MetricNumber);
               });
        }

        [Trace]
        public bool isPerformanceAwardType(ForfeitureRateOverride forfeitureRateOverride)
        {
            if(string.IsNullOrWhiteSpace(forfeitureRateOverride.AwardType))
            { 
            return false;
            }

            AwardType awardType = new AwardEnumTranslator().TranslateAwardType(forfeitureRateOverride.AwardType);
            return AwardEnumHelper.IsPerformance(awardType);
           
        }
    }
}