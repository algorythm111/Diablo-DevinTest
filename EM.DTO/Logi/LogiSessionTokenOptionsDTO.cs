using System;

namespace EM.DTO.Logi
{
    /// <summary>
    /// Session Token Options
    /// </summary>
    public class LogiSessionTokenOptionsDto
    {
        public string SessionId { get; set; }
        public TimeSpan TokenLifetime { get; set; }
    }

}
