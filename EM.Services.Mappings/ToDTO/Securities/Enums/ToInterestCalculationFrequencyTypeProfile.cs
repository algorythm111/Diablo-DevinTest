using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities.Enums
{
    /// <summary>
    /// Automapper configuration for the <see cref="InterestCalculationFrequencyType"/> enumeration.
    /// </summary>
    /// <seealso cref="Profile"/>
    /// <inheritdoc cref="Profile"/>
    public sealed class ToInterestCalculationFrequencyTypeProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterestCalculationFrequencyType, string>()
                .ConvertUsing(e => e.GetDescription());
        }
    }
}