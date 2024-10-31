using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// Provides a profile for mapping <see cref="InterestRateDto"/> objects to
    /// <see cref="InterestRate"/> objects.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public class FromInterestRateDtoProfile : Profile
    {
        /// <summary>
        /// Configures the mapping profile.
        /// </summary>
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterestRateDto, InterestRate>().IgnoreAllNonExisting();
        }
    }
}