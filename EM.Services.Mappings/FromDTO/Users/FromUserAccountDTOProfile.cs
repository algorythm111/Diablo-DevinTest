using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// User Accounts DTO to Simple User Accounts BO
    /// </summary>
    public class FromUserAccountDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserAccountDTO, SimpleUserAccount>()
                .ForMember(dest => dest.SSOEnabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.SSOEnabled)))
                .ForMember(dest => dest.AccountDisabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.AccountDisabled)))
                .ForMember(dest => dest.AccountPermanentDisabled, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.AccountPermanentDisabled)))
                .ForMember(dest => dest.PasswordMustChange, src => src.ResolveUsing(x => ReverseUserAccountEnumMapping.MapUserAccountYesNo(x.PasswordMustChange)))
                .IgnoreAllNonExisting();
        }
    }
}