using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// Provides a profile for mapping <see cref="InterestRateScheduleDto"/> objects to
    /// <see cref="InterestRateScheduleDto"/> objects.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    class FromInterestRateScheduleDtoProfile : Profile
    {
        /// <summary>
        /// Configures the mapping profile.
        /// </summary>
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterestRateScheduleDto, InterestRateSchedule>().IgnoreAllNonExisting();
        }
    }
}
