namespace EM.DTO.Logi
{
    /// <summary>
    /// Log On DTO
    /// </summary>
    public class LogiLogOnDTO
    {
        // Username
        public string AccountName { get; set; }
        public string Password { get; set; }
        public string CultureName { get; set; } = string.Empty;
        public bool DeleteOtherSessions { get; set; } = false;
        public bool isWindowsLogOn = false;
    }
}
