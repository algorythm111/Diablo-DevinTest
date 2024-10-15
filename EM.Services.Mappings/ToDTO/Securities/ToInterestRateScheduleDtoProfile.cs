using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Automapper configuration for the <see cref="InterestRateScheduleDto"/> class.
    /// </summary>
    /// <inheritdoc cref="AutoMapper.Profile"/>
    /// <seealso cref="AutoMapper.Profile"/>
    public sealed class ToInterestRateScheduleDtoProfile: Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterestRateSchedule, InterestRateScheduleDto>();
        }
    }
}
