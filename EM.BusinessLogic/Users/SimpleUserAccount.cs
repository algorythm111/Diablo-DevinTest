using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Users.Enums;

namespace EM.BusinessLogic.Users
{
    public class SimpleUserAccount : BaseEntity
    {
        public UserAccountsYesNo AccountDisabled { get; set; }
        public UserAccountsYesNo AccountPermanentDisabled { get; set; }
        public UserAccountsYesNo PasswordMustChange { get; set; }
        public UserAccountsYesNo SSOEnabled { get; set; }
    }
}