namespace EM.DTO.LOGI
{
    /// <summary>
    /// Log On DTO
    /// </summary>
    public class LogOnDTO
    {
        // Username
        string AccountName { get; set; }
        string Password { get; set; }
        string CultureName { get; set; } = string.Empty;
        bool DeleteOtherSessions { get; set; } = false;
        bool isWindowsLogOn = false;
    }
}
