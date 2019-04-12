using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <inheritdoc cref="Profile"/>
    public sealed class ToSeedCapitalOptionsDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalOptions, SeedCapitalOptionsDto>();
        }
    }
}