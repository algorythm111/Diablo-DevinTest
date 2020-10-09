using AutoMapper;
using EM.BusinessLogic.Analytics;
using EM.BusinessLogic.Analytics.Enums;
using EM.DTO.Analytics;
using EM.Utilities.Extensions;

namespace EM.Services.Mappings.FromDTO.Analytics
{
    /// <summary>
    /// <see cref="ManagementCarveOutSecurityDTO"/> to <see cref="ManagementCarveOutSecurity"/> 
    /// </summary>
    public class FromManagementCarveOutSecurityDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        protected override void Configure()
        {
            Mapper.CreateMap<ManagementCarveOutSecurityDTO, ManagementCarveOutSecurity>()
                .ForMember(dest => dest.CarveOutBasis,
                    src => src.ResolveUsing(x => EnumExtensions.GetValueFromDescription<CarveOutBasis>(x.CarveOutBasis)))
                .ForMember(dest => dest.PayoutBasis,
                    src => src.ResolveUsing(x => EnumExtensions.GetValueFromDescription<PayoutBasis>(x.PayoutBasis)));
        }
    }
}