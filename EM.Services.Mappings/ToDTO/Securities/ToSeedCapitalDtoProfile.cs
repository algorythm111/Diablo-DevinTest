using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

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
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapital, SeedCapitalDto>();
        }
    }
}