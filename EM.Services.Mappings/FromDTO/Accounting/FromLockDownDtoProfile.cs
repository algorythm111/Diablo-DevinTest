using AutoMapper;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.DTO.Accounting.LockDowns;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using System;

namespace EM.Services.Mappings.FromDTO.Accounting
{
    /// <summary>
    /// LockDownDto to LockDown
    /// </summary>
    public class FromLockDownDtoProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<LockDownDto, LockDown>()
                .ForMember(dest => dest.AsOfDate, opt => opt.MapFrom(src => ToDateTime(src.AsOfDate)))
                .IgnoreAllNonExisting();
        }

        private static DateTime ToDateTime(DateTimeOffset? src)
        {
            return src == null || src.Value == DateTime.MinValue || src.Value == default 
                                                ? DateTime.UtcNow 
                                                : new DateTime(src.Value.Year, src.Value.Month, src.Value.Day, src.Value.Hour, src.Value.Minute, 0);
        }
    }
}