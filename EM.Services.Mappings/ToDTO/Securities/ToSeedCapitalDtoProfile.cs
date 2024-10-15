using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Automapper configuration for the <see cref="SeedCapitalDto"/> class.
    /// </summary>
    /// <seealso cref="Profile"/>
    /// <inheritdoc cref="Profile"/>
    public sealed class ToSeedCapitalDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapital, SeedCapitalDto>();
        }
    }
}