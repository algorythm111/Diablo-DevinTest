using System;
using AutoMapper;
using EM.BusinessLogic.Securities;
using EM.DTO.Securities;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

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
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<SeedCapitalConversion, SeedCapitalConversionDto>()
                .ForMember(dto => dto.CalculatedConversionInterest,
                    config => config.MapFrom(conversion => GetCalculatedConversionInterest(conversion)))
                // Ignore both TotalConversionInterest and TotalConversionShares properties as they
                // are only used when creating new conversions
                // (i.e. SeedCapitalConversionDto to SeedCapitalConversion)
                .Ignore(dto => dto.TotalConversionInterest)
                .Ignore(dto => dto.TotalConversionShares)
                .IgnoreAllNonExisting();
        }

        /// <summary>
        /// Gets the system-calculated value for conversion interest was for the specified conversion.
        /// </summary>
        /// <param name="conversion">The <see cref="SeedCapitalConversion"/> business object to
        /// get the system-calculated conversion interest for.</param>
        /// <returns>A <see cref="decimal"/> value representing the system-calculated interest amount.</returns>
        /// <remarks>The value returned should be the same as <see cref="SeedCapitalConversion.ConversionInterest"/>
        /// if <see cref="SeedCapitalConversion.ConversionInterestOverridden"/> is <c>false</c>.</remarks>
        private static decimal GetCalculatedConversionInterest(SeedCapitalConversion conversion)
        {
            if (conversion.TotalConversionAmount == conversion.Principal) {
                //  No interest added to principal; assume SAFE seed capital security type
                return 0m;
            }

            if (!conversion.ConversionInterestOverridden) {
                return conversion.ConversionInterest;
            }

            try {
                return Math.Round(conversion.CalculatedConversionShares * conversion.DiscountPurchasePrice
                                  - conversion.Principal, 2);
            } catch {
                return conversion.ConversionInterest;
            }
        }
    }
}