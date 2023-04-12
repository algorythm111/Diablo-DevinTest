using AutoMapper;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Securities;
using EM.Services.Mappings.FromDTO.Securities;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Transactions
{
    /// <summary>
    /// Provides a profile for mapping <see cref="SeedCapitalIssuanceDto"/> objects to
    /// <see cref="SeedCapitalIssuance"/> objects.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public class FromSeedCapitalIssuanceDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalIssuanceDto, SeedCapitalIssuance>()
                .ForMember(source => source.GrantPackageCode,
                    config => config.ResolveUsing(dto => dto.GrantPkgCode))
                .ForMember(source => source.FractionalSharePayoutMethod,
                    config => config.ResolveUsing(dto => dto.FractionalSharePayoutMethod.ToFractionalPayoutMethodType()))
                .ForMember(source => source.InterestPaymentMethod,
                    config => config.ResolveUsing(dto => dto.InterestPaymentMethod.ToInterestPaymentMethodType()))
                .ForMember(source => source.IssuanceType,
                    config => config.ResolveUsing(dto => ReverseSecurityEnumMapping.MapIssueType(dto.IssuanceType)))
                .ForMember(source => source.Status, 
                    config => config.ResolveUsing(dto => ReverseSecurityEnumMapping.MapSeedCapitalSecurityIssueStatus(dto.Status)))
                .IgnoreAllNonExisting();
        }
    }
}