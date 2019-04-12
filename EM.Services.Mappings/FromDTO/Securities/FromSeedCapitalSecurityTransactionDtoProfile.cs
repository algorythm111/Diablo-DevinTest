using System;
using AutoMapper;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.DTO.Transactions;
using EM.Entities.Helpers;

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
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalSecurityTransactionDTO, SeedCapitalSecurityTransaction>()
                .ForMember(source => source.IssueTypeCode, config => config.ResolveUsing(t => ReverseSecurityEnumMapping.MapNullableIssueType(t.IssueTypeCode)))
                .ForMember(source => source.Status, 
                    config => config.ResolveUsing(t => ReverseSecurityEnumMapping.MapSeedCapitalSecurityIssueStatus(t.Status)))
                .ForMember(d => d.InterestPaymentMethod,
                config => config.ResolveUsing(dto =>
                    dto.InterestPaymentMethod.ToInterestPaymentMethodType()));
        }
    }
}