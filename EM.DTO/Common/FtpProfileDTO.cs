namespace EM.DTO.Common
{
    public class FtpProfileDTO
    {
        public string FtpDomain { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PasswordDBI { get; set; }
        public bool UseSFTP { get; set; }
        public string ExpirationDate { get; set; }
    }
}
