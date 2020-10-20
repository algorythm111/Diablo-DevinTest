using System;

namespace EM.DTO.Users
{
    public class UserAccountDTO
    {
        public int Id { get; set; }
        public string LoginId { get; set; }
        public string DisplayLoginId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public bool NotUserAtLarge { get; set; }
        public string RoleName { get; set; }
        public string SecurityLevel { get; set; }
        public string UpperName { get; set; }
        public DateTime? LastLogin { get; set; }
        public string SSOEnabled { get; set; }
        public decimal CompanyId { get; set; }
        public string EquityholderCode { get; set; }
        public string Status { get; set; }
        public bool PasswordChangeEnabled { get; set; }
        public string UserAtLarge { get; set; }
        public string ChangeSecurityLevel { get; set; }
        public string PasswordMustChange { get; set; }
        public string AccountDisabled { get; set; }
        public string AccountPermanentDisabled { get; set; }
    }
}
