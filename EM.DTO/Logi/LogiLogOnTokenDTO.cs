namespace EM.DTO.LOGI
{
    /// <summary>
    /// Log On Token DTO
    /// </summary>
    public class LogiLogOnTokenDTO
    {
        public string EffectiveAccountName { get; set; }
        public string AccountName { get; set; }
        public string Password { get; set; }

        public bool isWindowsLogOn = false;
    }
    public class LogOnTokenRequest
    {
        public string LogOnToken { get; set; }
    }
}
