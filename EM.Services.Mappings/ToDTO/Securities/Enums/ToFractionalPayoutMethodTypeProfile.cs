using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities.Enums
{
    /// <summary>
    /// Automapper configuration for the <see cref="FractionalPayoutMethodType"/> enumeration.
    /// </summary>
    /// <seealso cref="Profile"/>
    /// <inheritdoc cref="Profile"/>
    public sealed class ToFractionalPayoutMethodTypeProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<FractionalPayoutMethodType, string>()
                .ConvertUsing(e => e.GetDescription());
        }
    }
}