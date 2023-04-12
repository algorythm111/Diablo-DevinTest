using AutoMapper;
using EM.BusinessLogic.Transactions.SeedCapital;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Securities
{
    /// <summary>
    /// Automapper configuration for the <see cref="SeedCapitalIssuanceDto"/> class.
    /// </summary>
    /// <seealso cref="Profile"/>
    /// <inheritdoc cref="Profile"/>
    internal class ToSeedCapitalIssuanceDtoProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalIssuance, SeedCapitalIssuanceDto>()
                .ForMember(dto => dto.GrantPkgCode,
                    config => config.ResolveUsing(bo => bo.GrantPackageCode))
                .ForMember(dto => dto.FractionalSharePayoutMethod,
                    config => config.ResolveUsing(bo => bo.FractionalSharePayoutMethod.GetDescription()))
                .ForMember(dto => dto.InterestPaymentMethod,
                    config => config.ResolveUsing(bo => bo.InterestPaymentMethod.GetDescription()))
                .ForMember(dto => dto.IssuanceType,
                    config => config.ResolveUsing(bo => bo.IssuanceType.GetDescription()))
                .ForMember(dto => dto.Status,
                    config => config.ResolveUsing(bo => bo.Status.GetDescription()))
                .IgnoreAllNonExisting();
        }
    }
}