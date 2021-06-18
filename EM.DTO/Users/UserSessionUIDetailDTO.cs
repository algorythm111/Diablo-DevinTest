namespace EM.DTO.Users
{
    public class UserSessionUIDetailDTO
    {
        public string SUID { get; set; }
        public bool IsEmployeeOnly { get; set; }
        public bool UseLegacyParticipantPortal { get; set; }
        public bool PasswordMustChange { get; set; }
        public bool IsSSOEnabled { get; set; }
        public string SociousReturnURL { get; set; }
        public bool IsUXFlagSet { get; set; }
        public bool HasMultipleRoles { get; set; }
        public bool HasMultipleCompanies { get; set; }
        public string InvestorViewUrl { get; set; }
        public bool HasInvestorViewRole { get; set; }
        public string Section16PortalUrl { get; set; }
        public bool HasSection16Role { get; set; }
        public int SessionID { get; set; }
    }
}
