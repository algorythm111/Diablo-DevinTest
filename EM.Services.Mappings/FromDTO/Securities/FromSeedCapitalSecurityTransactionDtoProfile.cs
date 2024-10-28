using AutoMapper;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Transactions;
using EM.DTO.Transactions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// Provides a profile for mapping <see cref="SeedCapitalSecurityTransactionDTO"/> objects to
    /// <see cref="SeedCapitalSecurityTransaction"/> objects.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public class FromSeedCapitalSecurityTransactionDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalSecurityTransactionDTO, SeedCapitalSecurityTransaction>()
                .ForMember(source => source.IssueTypeCode,
                    config => config.ResolveUsing(dto => ReverseSecurityEnumMapping.MapNullableIssueType(dto.IssueTypeCode)))
                .ForMember(source => source.Status,
                    config => config.ResolveUsing(dto => ReverseSecurityEnumMapping.MapSeedCapitalSecurityIssueStatus(dto.Status)))
                .ForMember(source => source.InterestPaymentMethod,
                    config => config.ResolveUsing(dto => dto.InterestPaymentMethod.ToInterestPaymentMethodType()));
        }
    }
}