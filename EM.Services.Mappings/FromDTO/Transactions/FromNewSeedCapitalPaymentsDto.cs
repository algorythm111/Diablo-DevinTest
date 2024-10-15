using AutoMapper;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Securities;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// Provides a profile for mapping <see cref="NewSeedCapitalPaymentsDto"/> objects to
    /// <see cref="NewSeedCapitalPayments"/> objects.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public class FromNewSeedCapitalPaymentsDto : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<NewSeedCapitalPaymentsDto, NewSeedCapitalPayments>();
        }
    }
}