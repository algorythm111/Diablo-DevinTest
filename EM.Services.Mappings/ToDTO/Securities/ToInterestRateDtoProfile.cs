using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Automapper configuration for the <see cref="InterestRateDto"/> class.
    /// </summary>
    /// <inheritdoc cref="AutoMapper.Profile"/>
    /// <seealso cref="AutoMapper.Profile"/>
    public sealed class ToInterestRateDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<InterestRate, InterestRateDto>();
        }
    }
}