
namespace EM.DTO.LOGI
{
    /// <summary>
    /// Account Data dto used for creating new account on to Logi Symphony
    /// </summary>
    public class AccountDataDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string AccountType { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool TrackLogOnHistory { get; set; } = true;
        public int LogOnCount { get; set; }
        public SeatKindDTO SeatKind { get; set; }
        public bool IsSeatReserved { get; set; } = false;
        public string Password { get; set; }
        public bool CanChangePassword { get; set; }
        public string DisplayName { get; set; }
        public string EmailAddress { get; set; }
        public bool IsAccountExpired { get; set; } = false;
        public bool IsPasswordExpired { get; set; } = false;
        public bool IsLocked { get; set; } = false;

    }
}
