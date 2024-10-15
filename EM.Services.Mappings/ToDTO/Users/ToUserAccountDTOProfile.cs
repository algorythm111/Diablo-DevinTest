using AutoMapper;
using EM.BusinessLogic.Users;
using EM.DTO.Users;
using EM.Utilities.Extensions;
using Datadog.Trace.Annotations;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// User Accounts to User Accounts DTO
    /// </summary>
    public class ToUserAccountDTOProfile : Profile
    {
        /// <summary>
        /// Automapper configuration
        /// </summary>
        [Trace]
        protected override void Configure()
        {
            Mapper.CreateMap<UserAccount, UserAccountDTO>()
                .ForMember(dest => dest.SSOEnabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.SSOEnabled)))
                .ForMember(dest => dest.UserAtLarge, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.UserAtLarge)))
                .ForMember(dest => dest.PasswordMustChange, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.PasswordMustChange)))
                .ForMember(dest => dest.AccountPermanentDisabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.AccountPermanentDisabled)))
                .ForMember(dest => dest.AccountDisabled, src => src.ResolveUsing(x => UserAccountEnumMapping.MapUserAccountYesNo(x.AccountDisabled)))
                .ForMember(dest => dest.Status, src => src.ResolveUsing(x => UserAccountEnumMapping.MapuUserAccountStatus(x.Status)))
                .IgnoreAllNonExisting();
        }
    }
}