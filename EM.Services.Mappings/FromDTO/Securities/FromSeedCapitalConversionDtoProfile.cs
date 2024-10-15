using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// Automapper configuration that maps <see cref="SeedCapitalConversionDto"/> instances to
    /// <see cref="SeedCapitalConversion"/> instances.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public sealed class FromSeedCapitalConversionDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalConversionDto, SeedCapitalConversion>()
                .Ignore(c => c.ConversionSharesOverridden)
                .IgnoreAllNonExisting();
        }
    }
}