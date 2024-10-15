using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// AwardTempTaxableEvent to AwardTempTaxableEventDTO
    /// </summary>
    public class ToAwardTempTaxableEventDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<AwardTempTaxableEvent, AwardTempTaxableEventDTO>();
        }
    }
    /// <summary>
    /// GrantTempOptionNum to GrantTempOptionNumDTO
    /// </summary>
    public class ToGrantTempOptionNumDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantTempOptionNum, GrantTempOptionNumDTO>();
        }
    }
    /// <summary>
    /// GrantTempPerformanceOption to GrantTempPerformanceOptionDTO
    /// </summary>
    public class ToGrantTempPerformanceOptionDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<GrantTempPerformanceOption, GrantTempPerformanceOptionDTO>();
        }
    }
    /// <summary>
    /// PerformanceAwardTempData to PerformanceAwardTempDataDTO
    /// </summary>
    public class ToPerformanceAwardTempDataDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<PerformanceAwardTempData, PerformanceAwardTempDataDTO>();
        }
    }
}