namespace EM.DTO.Logi
{
    /// <summary>
    /// Logi Account Dto
    /// </summary>
    public class LogiAccountDto
    {
        public LogiAccountDto(string loginName, int userId, int companyId, int roleId, int securityLevel, string suid)
        {
            LoginName = loginName;
            UserId = userId;
            CompanyId = companyId;
            RoleId = roleId;
            SecurityLevel = securityLevel;
            SUID = suid;
        }

        public string LoginName { get; set; }
        public int UserId { get; set; }
        public int CompanyId { get; set; }
        public int RoleId { get; set; }
        public int SecurityLevel { get; set; }
        public string SUID { get; set; }
    }
}
