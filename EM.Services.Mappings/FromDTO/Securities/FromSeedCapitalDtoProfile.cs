using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Entities.Helpers;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Securities
{
    /// <summary>
    /// Provides a profile for mapping <see cref="SeedCapitalDto"/> objects to
    /// <see cref="SeedCapital"/> objects.
    /// </summary>
    /// <inheritdoc cref="Profile"/>
    /// <seealso cref="Profile"/>
    public class FromSeedCapitalDtoProfile : Profile
    {
        /// <summary>
        /// Configures the mapping profile.
        /// </summary>
        /// <inheritdoc cref="Profile.Configure"/>
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalDto, SeedCapital>()
                .ForMember(d => d.AccrualDays,
                    config => config.ResolveUsing(dto => dto.AccrualDays.ToAccrualDaysType()))
                .ForMember(d => d.FractionalSharePayoutMethod,
                    config => config.ResolveUsing(dto =>
                                                      dto.FractionalSharePayoutMethod.ToFractionalPayoutMethodType()))
                .ForMember(d => d.InterestPaymentMethod,
                    config => config.ResolveUsing(dto =>
                                                      dto.InterestPaymentMethod.ToInterestPaymentMethodType()))
                .ForMember(d => d.InterestCalculationFrequency,
                    config => config.ResolveUsing(dto =>
                                                      dto.InterestCalculationFrequency
                                                          .ToInterestCalculationFrequencyType()))
                .ForMember(d => d.SecurityType,
                    config => config.ResolveUsing(dto => dto.SecurityType.ToSecurityType()))
                .IgnoreAllNonExisting();
        }
    }
}