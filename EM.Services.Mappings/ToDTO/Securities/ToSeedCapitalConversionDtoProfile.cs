using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Automapper configuration for mapping <see cref="SeedCapitalConversion"/> instances to
    /// <see cref="SeedCapitalConversionDto"/> instances.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public class ToSeedCapitalConversionDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalConversion, SeedCapitalConversionDto>();
        }
    }
}