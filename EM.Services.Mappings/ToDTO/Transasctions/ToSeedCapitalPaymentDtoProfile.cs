using AutoMapper;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Transasctions
{
    /// <summary>
    /// Automapper configuration for mapping <see cref="SeedCapitalPayment"/> types to
    /// <see cref="SeedCapitalPaymentDto"/> types.
    /// This class cannot be inherited.
    /// </summary>
    /// <seealso cref="Profile"/>
    /// <inheritdoc cref="Profile"/>
    public sealed class ToSeedCapitalPaymentDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalPayment, SeedCapitalPaymentDto>().IgnoreAllNonExisting();
        }
    }
}