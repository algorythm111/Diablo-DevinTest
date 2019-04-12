using AutoMapper;
using EM.BusinessLogic.Securities.Enums;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.ToDTO.Securities.Enums
{
    /// <summary>
    /// Automapper configuration for the <see cref="InterestPaymentMethodType"/> enumeration.
    /// </summary>
    /// <seealso cref="Profile"/>
    /// <inheritdoc cref="Profile"/>
    public sealed class ToInterestPaymentMethodTypeProfile : Profile
    {
        /// <inheritdoc cref="Profile.Configure"/>
        protected override void Configure()
        {
            Mapper.CreateMap<InterestPaymentMethodType, string>()
                .ConvertUsing(e => e.GetDescription());
        }
    }
}