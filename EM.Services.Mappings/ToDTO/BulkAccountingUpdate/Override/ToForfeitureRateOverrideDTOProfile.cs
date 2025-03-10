using AutoMapper;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.DTO.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.Entities.Helpers;
using EM.BusinessLogic.Awards.Helpers;

namespace EM.Services.Mappings.ToDTO.BulkAccountingUpdate.Override
{
    /// <summary>
    /// ForfeitureRateOverride to forfeitureRateOverrideDTO
    /// </summary>
    public class ToForfeitureRateOverrideDTOProfile : Profile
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
                   opt.PreCondition(f => isBasePerformanceAwardType(f));
                   opt.MapFrom(src => src.MetricNumber);
               });
        }

        [Trace]
        public bool isBasePerformanceAwardType(ForfeitureRateOverride forfeitureRateOverride)
        {
            if (string.IsNullOrWhiteSpace(forfeitureRateOverride.AwardType))
            {
                return false;
            }

            return _awardEnumTranslator.TranslateAwardType(forfeitureRateOverride.AwardType).IsBasePerformanceGrant();
            

        }
    }
}