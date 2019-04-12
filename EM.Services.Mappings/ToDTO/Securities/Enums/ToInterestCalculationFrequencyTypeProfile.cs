using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;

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
        protected override void Configure()
        {
            Mapper.CreateMap<InterestCalculationFrequencyType, string>()
                .ConvertUsing(e => e.GetDescription());
        }
    }
}