namespace EM.BusinessLogic.Common
{
    public class FtpProfile
    {
        public string FtpDomain { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PasswordDBI { get; set; }
        public bool UseSFTP { get; set; }

        public string ExpirationDate { get; set; }

        public FtpProfile()
        {
            
        }

        public FtpProfile(string ftpDomain, string userName, string password, string passwordDBI, bool useSFTP)
        {
            this.FtpDomain = ftpDomain;
            this.Username = userName;
            this.Password = password;
            this.PasswordDBI = passwordDBI;
            this.UseSFTP = useSFTP;
        }
    }
}
