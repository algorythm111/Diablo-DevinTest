using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <inheritdoc cref="Profile"/>
    public sealed class ToSeedCapitalOptionsDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalOptions, SeedCapitalOptionsDto>();
        }
    }
}